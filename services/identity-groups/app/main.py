import secrets
from fastapi import FastAPI, Depends, HTTPException, Header, status
from fastapi.responses import JSONResponse
from sqlalchemy.orm import Session
from sqlalchemy import select
from app.database import Base, engine, get_db
from app.models import Group, GroupMembership
from app.auth import CurrentUser, get_current_user, verify_internal_key
from pydantic import BaseModel
from fastapi.middleware.cors import CORSMiddleware
from app.schemas import AuthorizeRequest, AuthorizeResponse
from app.config import settings




Base.metadata.create_all(bind=engine)
INTERNAL_API_KEY = settings.internal_api_key

app = FastAPI(title="PCS1 - Identity & Groups", version="0.1.0")

def verify_internal_key(x_internal_api_key: str = Header(...)):
    if x_internal_api_key != INTERNAL_API_KEY:
        raise HTTPException(status_code=403, detail="Invalid internal API key")

app.add_middleware(
    CORSMiddleware,
    allow_origins=["http://localhost:5173"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

@app.exception_handler(HTTPException)
async def http_exception_handler(request, exc: HTTPException):
    return JSONResponse(
        status_code=exc.status_code,
        content={"status": exc.status_code, "title": "Request Error", "detail": str(exc.detail)},
    )

class CreateGroupRequest(BaseModel):
    name: str

class JoinGroupRequest(BaseModel):
    invite_code: str

@app.get("/health")
def health():
    return {"status": "ok"}

@app.post("/groups", status_code=status.HTTP_201_CREATED)
def create_group(
    body: CreateGroupRequest,
    user: CurrentUser = Depends(get_current_user),
    db: Session = Depends(get_db),
):
    group = Group(
        name=body.name.strip(),
        owner_id=user.sub,
        invite_code=secrets.token_urlsafe(6)[:8].upper(),
    )
    db.add(group)
    db.flush()
    db.add(GroupMembership(group_id=group.id, user_id=user.sub))
    db.commit()
    db.refresh(group)
    return {
        "id": group.id,
        "name": group.name,
        "owner_id": group.owner_id,
        "invite_code": group.invite_code,
        "created_at": group.created_at,
    }

@app.get("/groups")
def list_my_groups(
    user: CurrentUser = Depends(get_current_user),
    db: Session = Depends(get_db),
):
    if user.is_admin:
        groups = db.scalars(select(Group)).all()
    else:
        groups = db.scalars(
            select(Group)
            .join(GroupMembership, GroupMembership.group_id == Group.id)
            .where(GroupMembership.user_id == user.sub)
        ).all()
    return [
        {"id": g.id, "name": g.name, "owner_id": g.owner_id, "invite_code": g.invite_code}
        for g in groups
    ]

@app.post("/groups/join")
def join_group(
    body: JoinGroupRequest,
    user: CurrentUser = Depends(get_current_user),
    db: Session = Depends(get_db),
):
    group = db.scalar(select(Group).where(Group.invite_code == body.invite_code.strip().upper()))
    if not group:
        raise HTTPException(status_code=404, detail="Invalid invite code")

    existing = db.scalar(
        select(GroupMembership).where(
            GroupMembership.group_id == group.id,
            GroupMembership.user_id == user.sub,
        )
    )
    if existing:
        raise HTTPException(status_code=409, detail="Already a member of this group")

    db.add(GroupMembership(group_id=group.id, user_id=user.sub))
    db.commit()
    return {"group_id": group.id, "name": group.name, "user_id": user.sub}

@app.get("/internal/groups/{group_id}/members/{user_id}", dependencies=[Depends(verify_internal_key)])
def check_membership(group_id: str, user_id: str, db: Session = Depends(get_db)):
    group = db.get(Group, group_id)
    if not group:
        raise HTTPException(status_code=404, detail="Group not found")
    membership = db.scalar(
        select(GroupMembership).where(
            GroupMembership.group_id == group_id,
            GroupMembership.user_id == user_id,
        )
    )
    return {
        "group_id": group_id,
        "user_id": user_id,
        "is_member": membership is not None,
        "is_owner": group.owner_id == user_id,
    }

@app.get(
    "/internal/authorize",
    response_model=AuthorizeResponse,
    dependencies=[Depends(verify_internal_key)],
)
def authorize_action(payload: AuthorizeRequest, db: Session = Depends(get_db)):
    group = db.query(Group).filter(Group.id == payload.group_id).first()
    if not group:
        return AuthorizeResponse(allowed=False, reason="Group not found")

    membership = (
        db.query(GroupMembership)
        .filter(
            GroupMembership.group_id == payload.group_id,
            GroupMembership.user_id == payload.user_id,
        )
        .first()
    )

    is_organizer = str(group.owner_id) == str(payload.user_id)

    if payload.action in {"manage_group", "create_match", "remove_member"}:
        if is_organizer:
            return AuthorizeResponse(allowed=True)
        return AuthorizeResponse(allowed=False, reason="User is not an organizer of this group")

    if payload.action in {"view_group", "join_match"}:
        if membership is not None or is_organizer:
            return AuthorizeResponse(allowed=True)
        return AuthorizeResponse(allowed=False, reason="User is not a member of this group")

    return AuthorizeResponse(allowed=False, reason="Unsupported action")
