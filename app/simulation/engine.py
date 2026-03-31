"""Discrete-event simulation engine (SimPy)."""

from __future__ import annotations

import random
from dataclasses import dataclass

import pandas as pd
import simpy

from app.domain.schemas import EvaluationWeights, SimulationConfig
from app.services.calculation_service import (
    calculate_individual_artifact_score,
    calculate_projected_final,
    classify_student,
)
from app.services.contribution_service import control_cv_to_target, evolve_factor


@dataclass(slots=True)
class StudentState:
    student_id: int
    student_name: str
    group_id: int
    profile: str
    factor: float
    artifact_score_total: float = 0.0
    activity_score_total: float = 0.0
    exam_score: float = 20.0


def run_simulation(
    students_df: pd.DataFrame,
    config: SimulationConfig,
    weights: EvaluationWeights,
    scenario: str,
) -> pd.DataFrame:
    """Run one simulation scenario and return per-student per-sprint records."""
    weights.validate()
    rng = random.Random(config.random_seed)
    env = simpy.Environment()

    states = [
        StudentState(
            student_id=int(row.student_id),
            student_name=str(row.student_name),
            group_id=int(row.group_id),
            profile=str(row.profile),
            factor=float(row.initial_factor),
        )
        for _, row in students_df.iterrows()
    ]

    artifact_per_sprint = weights.artifact_points_total / config.num_sprints
    activity_per_week = weights.activities_points_total / (config.num_sprints * config.weeks_per_sprint)
    group_ids = sorted({s.group_id for s in states})
    group_quality = {gid: rng.uniform(0.6, 1.0) for gid in group_ids}

    records: list[dict] = []

    def academic_process():
        for sprint in range(1, config.num_sprints + 1):
            for week in range(1, config.weeks_per_sprint + 1):
                for st in states:
                    weekly_perf = rng.uniform(0.5, 1.0)
                    st.activity_score_total += activity_per_week * weekly_perf
                yield env.timeout(1)

            for gid in group_ids:
                group_score = artifact_per_sprint * group_quality[gid] * rng.uniform(0.85, 1.0)
                for st in [x for x in states if x.group_id == gid]:
                    individual = calculate_individual_artifact_score(group_score, st.factor)
                    st.artifact_score_total += individual

            evolved = [evolve_factor(st.profile, sprint, st.factor, rng) for st in states]
            if scenario == "cv21_controlled":
                evolved = control_cv_to_target(evolved, config.target_cv)
            for st, factor in zip(states, evolved, strict=True):
                st.factor = factor
                elapsed_weeks = sprint * config.weeks_per_sprint
                accumulated = st.exam_score + st.artifact_score_total + st.activity_score_total
                projected = calculate_projected_final(
                    accumulated_score=accumulated,
                    elapsed_weeks=elapsed_weeks,
                    total_weeks=config.num_sprints * config.weeks_per_sprint,
                )
                records.append(
                    {
                        "scenario": scenario,
                        "sprint": sprint,
                        "student_id": st.student_id,
                        "student_name": st.student_name,
                        "group_id": st.group_id,
                        "profile": st.profile,
                        "factor": st.factor,
                        "artifact_score_total": st.artifact_score_total,
                        "activity_score_total": st.activity_score_total,
                        "exam_score": st.exam_score,
                        "accumulated_score": accumulated,
                        "projected_final": projected,
                        "status": classify_student(projected),
                    }
                )

    env.process(academic_process())
    env.run()
    return pd.DataFrame(records)
