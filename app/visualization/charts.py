"""Chart generation utilities using Matplotlib/Seaborn."""

from __future__ import annotations

import matplotlib.pyplot as plt
import pandas as pd
import seaborn as sns

sns.set_theme(style="whitegrid")


def plot_mean_score_by_sprint(df: pd.DataFrame):
    fig, ax = plt.subplots(figsize=(8, 4))
    sns.lineplot(data=df, x="sprint", y="accumulated_score", hue="scenario", ax=ax, estimator="mean")
    ax.set_title("Evolução da nota média por sprint")
    return fig


def plot_final_distribution(df: pd.DataFrame):
    final_df = df[df["sprint"] == df["sprint"].max()]
    fig, ax = plt.subplots(figsize=(8, 4))
    sns.histplot(data=final_df, x="accumulated_score", hue="scenario", bins=12, ax=ax, kde=True)
    ax.set_title("Distribuição da nota final")
    return fig


def plot_factor_boxplot(df: pd.DataFrame):
    fig, ax = plt.subplots(figsize=(10, 4))
    sns.boxplot(data=df, x="sprint", y="factor", hue="scenario", ax=ax)
    ax.set_title("Fator individual por sprint")
    return fig


def plot_risk_heatmap(df: pd.DataFrame, scenario: str):
    sub = df[df["scenario"] == scenario].copy()
    sub["risk_score"] = 100 - sub["projected_final"]
    pivot = sub.pivot_table(index="student_name", columns="sprint", values="risk_score")
    fig, ax = plt.subplots(figsize=(10, 8))
    sns.heatmap(pivot, cmap="Reds", ax=ax)
    ax.set_title(f"Risco acadêmico aluno x sprint ({scenario})")
    return fig


def plot_status_stacked(summary_df: pd.DataFrame):
    pivot = summary_df.pivot(index="scenario", columns="status", values="count").fillna(0)
    fig, ax = plt.subplots(figsize=(8, 4))
    pivot.plot(kind="bar", stacked=True, ax=ax)
    ax.set_title("Aprovados / Recuperação / Reprovados")
    ax.set_ylabel("Quantidade")
    return fig


def plot_scenario_comparison(compare_df: pd.DataFrame):
    fig, ax = plt.subplots(figsize=(8, 4))
    sns.histplot(compare_df["delta"], bins=12, kde=True, ax=ax)
    ax.axvline(0, color="black", linestyle="--")
    ax.set_title("Comparação de cenário: delta (cv21 - livre)")
    return fig
