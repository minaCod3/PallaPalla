from typing import Literal
from pydantic import BaseModel, Field

ActionType = Literal[
    "view_group",
    "manage_group",
    "create_match",
    "join_match",
    "remove_member",
]

class AuthorizeRequest(BaseModel):
    user_id: str = Field(..., alias="userId")
    action: ActionType
    group_id: str = Field(..., alias="groupId")

    model_config = {"populate_by_name": True}

class AuthorizeResponse(BaseModel):
    allowed: bool
    reason: str | None = None
