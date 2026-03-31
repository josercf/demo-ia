"""Database helpers."""

from sqlalchemy import create_engine
from sqlalchemy.orm import sessionmaker

from app.domain.models import Base


def get_engine(db_url: str = "sqlite:///academic_simulator.db"):
    return create_engine(db_url, echo=False, future=True)


def init_db(db_url: str = "sqlite:///academic_simulator.db") -> sessionmaker:
    engine = get_engine(db_url)
    Base.metadata.create_all(engine)
    return sessionmaker(bind=engine, expire_on_commit=False)
