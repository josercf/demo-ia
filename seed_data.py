"""Seed initial database and provide simulation-ready tables."""

from __future__ import annotations

import random

import pandas as pd
from sqlalchemy.orm import Session

from app.data.database import init_db
from app.domain.models import (
    AssessmentItem,
    Classroom,
    Course,
    Group,
    Module,
    Sprint,
    Student,
    Week,
)
from app.domain.schemas import PROFILE_TYPES


def seed_database(db_url: str = "sqlite:///academic_simulator.db", seed: int = 42) -> None:
    rng = random.Random(seed)
    SessionLocal = init_db(db_url)
    with SessionLocal() as session:  # type: Session
        _clear_data(session)
        course = Course(name="Engenharia de Software")
        module = Module(name="Módulo Ágil", course=course)
        classroom = Classroom(name="Turma 2026-1", module=module, num_sprints=10, weeks_per_sprint=2)
        session.add_all([course, module, classroom])
        session.flush()

        groups = [Group(name=f"Grupo {i}", classroom=classroom) for i in range(1, 6)]
        session.add_all(groups)
        session.flush()

        students: list[Student] = []
        for i in range(1, 31):
            profile = PROFILE_TYPES[(i - 1) % len(PROFILE_TYPES)]
            group = groups[(i - 1) % len(groups)]
            students.append(
                Student(name=f"Aluno {i:02d}", profile=profile, classroom=classroom, group=group)
            )
        session.add_all(students)

        for sprint_idx in range(1, 11):
            sprint = Sprint(classroom=classroom, index=sprint_idx)
            session.add(sprint)
            session.flush()
            for w in range(1, 3):
                session.add(Week(sprint=sprint, index_in_sprint=w, global_week=(sprint_idx - 1) * 2 + w))

        session.add_all(
            [
                AssessmentItem(classroom=classroom, kind="exam", name="Prova Fixa", weight_points=20.0),
                AssessmentItem(classroom=classroom, kind="artifact", name="Artefatos", weight_points=40.0),
                AssessmentItem(classroom=classroom, kind="activity", name="Atividades", weight_points=40.0),
            ]
        )

        session.commit()


def build_students_dataframe(db_url: str = "sqlite:///academic_simulator.db", seed: int = 42) -> pd.DataFrame:
    rng = random.Random(seed)
    SessionLocal = init_db(db_url)
    with SessionLocal() as session:
        students = session.query(Student).all()
        data = []
        for st in students:
            if st.profile == "estavel_alto":
                initial = rng.uniform(0.85, 0.98)
            elif st.profile == "estavel_medio":
                initial = rng.uniform(0.65, 0.8)
            elif st.profile == "estavel_baixo":
                initial = rng.uniform(0.35, 0.55)
            elif st.profile == "crescimento_gradual":
                initial = rng.uniform(0.4, 0.6)
            elif st.profile == "queda_engajamento":
                initial = rng.uniform(0.8, 0.95)
            else:
                initial = rng.uniform(0.45, 0.9)

            data.append(
                {
                    "student_id": st.id,
                    "student_name": st.name,
                    "group_id": st.group_id,
                    "profile": st.profile,
                    "initial_factor": round(initial, 3),
                }
            )
    return pd.DataFrame(data)


def _clear_data(session: Session) -> None:
    for model in [Week, Sprint, Student, Group, AssessmentItem, Classroom, Module, Course]:
        session.query(model).delete()
    session.commit()


if __name__ == "__main__":
    seed_database()
    print("Database seeded.")
