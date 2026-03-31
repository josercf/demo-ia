"""SQLAlchemy ORM models for the academic simulator MVP."""

from __future__ import annotations

from sqlalchemy import Float, ForeignKey, Integer, String
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship


class Base(DeclarativeBase):
    """Base class for ORM mappings."""


class Course(Base):
    __tablename__ = "courses"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    name: Mapped[str] = mapped_column(String(120), unique=True)
    modules: Mapped[list[Module]] = relationship(back_populates="course")


class Module(Base):
    __tablename__ = "modules"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    name: Mapped[str] = mapped_column(String(120))
    course_id: Mapped[int] = mapped_column(ForeignKey("courses.id"))

    course: Mapped[Course] = relationship(back_populates="modules")
    classrooms: Mapped[list[Classroom]] = relationship(back_populates="module")


class Classroom(Base):
    __tablename__ = "classrooms"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    name: Mapped[str] = mapped_column(String(120))
    module_id: Mapped[int] = mapped_column(ForeignKey("modules.id"))
    num_sprints: Mapped[int] = mapped_column(Integer, default=10)
    weeks_per_sprint: Mapped[int] = mapped_column(Integer, default=2)

    module: Mapped[Module] = relationship(back_populates="classrooms")
    students: Mapped[list[Student]] = relationship(back_populates="classroom")
    groups: Mapped[list[Group]] = relationship(back_populates="classroom")
    sprints: Mapped[list[Sprint]] = relationship(back_populates="classroom")
    assessment_items: Mapped[list[AssessmentItem]] = relationship(back_populates="classroom")


class Student(Base):
    __tablename__ = "students"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    name: Mapped[str] = mapped_column(String(120))
    profile: Mapped[str] = mapped_column(String(40))
    classroom_id: Mapped[int] = mapped_column(ForeignKey("classrooms.id"))
    group_id: Mapped[int | None] = mapped_column(ForeignKey("groups.id"), nullable=True)

    classroom: Mapped[Classroom] = relationship(back_populates="students")
    group: Mapped[Group] = relationship(back_populates="students")
    contributions: Mapped[list[StudentContribution]] = relationship(back_populates="student")


class Group(Base):
    __tablename__ = "groups"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    name: Mapped[str] = mapped_column(String(120))
    classroom_id: Mapped[int] = mapped_column(ForeignKey("classrooms.id"))

    classroom: Mapped[Classroom] = relationship(back_populates="groups")
    students: Mapped[list[Student]] = relationship(back_populates="group")
    artifacts: Mapped[list[Artifact]] = relationship(back_populates="group")


class Sprint(Base):
    __tablename__ = "sprints"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    classroom_id: Mapped[int] = mapped_column(ForeignKey("classrooms.id"))
    index: Mapped[int] = mapped_column(Integer)

    classroom: Mapped[Classroom] = relationship(back_populates="sprints")
    weeks: Mapped[list[Week]] = relationship(back_populates="sprint")
    artifacts: Mapped[list[Artifact]] = relationship(back_populates="sprint")


class Week(Base):
    __tablename__ = "weeks"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    sprint_id: Mapped[int] = mapped_column(ForeignKey("sprints.id"))
    index_in_sprint: Mapped[int] = mapped_column(Integer)
    global_week: Mapped[int] = mapped_column(Integer)

    sprint: Mapped[Sprint] = relationship(back_populates="weeks")
    activities: Mapped[list[WeightedActivity]] = relationship(back_populates="week")


class AssessmentItem(Base):
    __tablename__ = "assessment_items"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    classroom_id: Mapped[int] = mapped_column(ForeignKey("classrooms.id"))
    kind: Mapped[str] = mapped_column(String(40))
    name: Mapped[str] = mapped_column(String(120))
    weight_points: Mapped[float] = mapped_column(Float)

    classroom: Mapped[Classroom] = relationship(back_populates="assessment_items")


class Artifact(Base):
    __tablename__ = "artifacts"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    sprint_id: Mapped[int] = mapped_column(ForeignKey("sprints.id"))
    group_id: Mapped[int] = mapped_column(ForeignKey("groups.id"))
    group_score: Mapped[float] = mapped_column(Float)

    sprint: Mapped[Sprint] = relationship(back_populates="artifacts")
    group: Mapped[Group] = relationship(back_populates="artifacts")


class WeightedActivity(Base):
    __tablename__ = "weighted_activities"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    week_id: Mapped[int] = mapped_column(ForeignKey("weeks.id"))
    student_id: Mapped[int] = mapped_column(ForeignKey("students.id"))
    score: Mapped[float] = mapped_column(Float)

    week: Mapped[Week] = relationship(back_populates="activities")


class Exam(Base):
    __tablename__ = "exams"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    classroom_id: Mapped[int] = mapped_column(ForeignKey("classrooms.id"))
    student_id: Mapped[int] = mapped_column(ForeignKey("students.id"))
    score: Mapped[float] = mapped_column(Float, default=20.0)


class StudentContribution(Base):
    __tablename__ = "student_contributions"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    student_id: Mapped[int] = mapped_column(ForeignKey("students.id"))
    sprint_id: Mapped[int] = mapped_column(ForeignKey("sprints.id"))
    factor: Mapped[float] = mapped_column(Float)

    student: Mapped[Student] = relationship(back_populates="contributions")


class SimulationRun(Base):
    __tablename__ = "simulation_runs"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    scenario_name: Mapped[str] = mapped_column(String(80))
    random_seed: Mapped[int] = mapped_column(Integer)


class ScenarioResult(Base):
    __tablename__ = "scenario_results"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    simulation_run_id: Mapped[int] = mapped_column(ForeignKey("simulation_runs.id"))
    student_id: Mapped[int] = mapped_column(ForeignKey("students.id"))
    sprint_index: Mapped[int] = mapped_column(Integer)
    score_accumulated: Mapped[float] = mapped_column(Float)
    projected_final: Mapped[float] = mapped_column(Float)
    status: Mapped[str] = mapped_column(String(40))
