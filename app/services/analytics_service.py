"""Analytical helpers for reporting and exports."""

from __future__ import annotations

from pathlib import Path

import pandas as pd


def final_snapshot(results_df: pd.DataFrame) -> pd.DataFrame:
    max_sprint = int(results_df["sprint"].max())
    return results_df[results_df["sprint"] == max_sprint].copy()


def scenario_summary(results_df: pd.DataFrame) -> pd.DataFrame:
    final_df = final_snapshot(results_df)
    summary = (
        final_df.groupby(["scenario", "status"], as_index=False)
        .size()
        .rename(columns={"size": "count"})
    )
    return summary


def compare_scenarios(free_df: pd.DataFrame, controlled_df: pd.DataFrame) -> pd.DataFrame:
    free_final = final_snapshot(free_df)[["student_id", "accumulated_score"]].rename(
        columns={"accumulated_score": "free_score"}
    )
    ctrl_final = final_snapshot(controlled_df)[["student_id", "accumulated_score"]].rename(
        columns={"accumulated_score": "cv21_score"}
    )
    merged = free_final.merge(ctrl_final, on="student_id", how="inner")
    merged["delta"] = merged["cv21_score"] - merged["free_score"]
    return merged


def export_csv(df: pd.DataFrame, output_path: str | Path) -> None:
    Path(output_path).parent.mkdir(parents=True, exist_ok=True)
    df.to_csv(output_path, index=False)
