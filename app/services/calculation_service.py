"""Core score calculations."""

from __future__ import annotations

from dataclasses import dataclass

import numpy as np


@dataclass(slots=True)
class StudentStanding:
    student_id: int
    accumulated_score: float
    projected_final: float
    status: str


def calculate_individual_artifact_score(group_score: float, contribution_factor: float) -> float:
    """Apply mandatory rule: student artifact score is group score times contribution factor."""
    return group_score * contribution_factor


def calculate_accumulated_score(exam_score: float, artifact_scores: list[float], activity_scores: list[float]) -> float:
    return exam_score + float(np.sum(artifact_scores)) + float(np.sum(activity_scores))


def calculate_projected_final(accumulated_score: float, elapsed_weeks: int, total_weeks: int) -> float:
    if elapsed_weeks <= 0:
        return 0.0
    projection = accumulated_score * (total_weeks / elapsed_weeks)
    return min(100.0, projection)


def coefficient_of_variation(values: list[float] | np.ndarray) -> float:
    arr = np.asarray(values)
    mean = float(np.mean(arr))
    if mean == 0:
        return 0.0
    std = float(np.std(arr, ddof=0))
    return std / mean


def classify_student(final_score: float) -> str:
    if final_score >= 70:
        return "aprovado"
    if final_score >= 50:
        return "recuperacao"
    return "reprovado"
