import jwt
from jwt import PyJWKClient
from fastapi import Depends, HTTPException, Header, status
from fastapi.security import HTTPBearer, HTTPAuthorizationCredentials
from pydantic import BaseModel
from app.config import settings

bearer_scheme = HTTPBearer()
jwks_client = PyJWKClient(settings.authentik_jwks_url)

class CurrentUser(BaseModel):
    sub: str
    email: str | None = None
    groups: list[str] = []

    @property
    def is_admin(self) -> bool:
        return "admins" in self.groups

def get_current_user(
    credentials: HTTPAuthorizationCredentials = Depends(bearer_scheme),
) -> CurrentUser:
    token = credentials.credentials
    try:
        signing_key = jwks_client.get_signing_key_from_jwt(token)
        payload = jwt.decode(
            token,
            signing_key.key,
            algorithms=["RS256"],
            audience=settings.authentik_client_id,
            issuer=settings.authentik_issuer,
        )
        return CurrentUser(
            sub=payload["sub"],
            email=payload.get("email"),
            groups=payload.get("groups", []),
        )
    except jwt.PyJWTError as exc:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail=f"Invalid or expired token: {exc}",
        )

def verify_internal_key(x_internal_api_key: str = Header(...)):
    if x_internal_api_key != settings.internal_api_key:
        raise HTTPException(status_code=403, detail="Invalid internal API key")
