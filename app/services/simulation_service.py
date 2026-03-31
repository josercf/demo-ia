"""High-level orchestration for scenario execution."""

from __future__ import annotations

import pandas as pd

from app.domain.schemas import EvaluationWeights, SimulationConfig
from app.services.analytics_service import compare_scenarios
from app.simulation.engine import run_simulation


def run_all_scenarios(
    students_df: pd.DataFrame,
    config: SimulationConfig,
    weights: EvaluationWeights,
) -> tuple[pd.DataFrame, pd.DataFrame, pd.DataFrame]:
    free_df = run_simulation(students_df, config=config, weights=weights, scenario="free_variation")
    controlled_df = run_simulation(students_df, config=config, weights=weights, scenario="cv21_controlled")
    combined = pd.concat([free_df, controlled_df], ignore_index=True)
    comparison = compare_scenarios(free_df, controlled_df)
    return combined, free_df, comparison
