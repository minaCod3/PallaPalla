from pydantic_settings import BaseSettings

class Settings(BaseSettings):
    database_url: str = "postgresql+psycopg://pcs1:pcs1pass@localhost:5432/identity_db"
    authentik_issuer: str  # e.g. http://localhost:9000/application/o/pallapalla/
    authentik_jwks_url: str  # e.g. http://server:9000/application/o/pallapalla/jwks/
    authentik_client_id: str
    internal_api_key: str = "dev-internal-key"

    class Config:
        env_file = ".env"

settings = Settings()
