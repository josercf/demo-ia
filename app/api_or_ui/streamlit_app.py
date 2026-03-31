"""Streamlit UI for the academic performance simulator."""

from __future__ import annotations

import streamlit as st

from app.domain.schemas import EvaluationWeights, SimulationConfig
from app.services.analytics_service import export_csv, scenario_summary
from app.services.simulation_service import run_all_scenarios
from app.visualization.charts import (
    plot_factor_boxplot,
    plot_final_distribution,
    plot_mean_score_by_sprint,
    plot_risk_heatmap,
    plot_scenario_comparison,
    plot_status_stacked,
)
from seed_data import build_students_dataframe, seed_database


st.set_page_config(page_title="Simulador Acadêmico", layout="wide")
st.title("Simulador Acadêmico de Desempenho Estudantil")

if st.button("Gerar seed inicial"):
    seed_database()
    st.success("Seed inicial criada com sucesso.")

st.header("Cadastro de turma")
classroom_name = st.text_input("Nome da turma", value="Turma 2026-1")
st.caption(f"Turma ativa: {classroom_name}")

st.header("Configuração dos pesos")
col1, col2, col3 = st.columns(3)
with col1:
    exam_points = st.number_input("Prova", min_value=0.0, max_value=100.0, value=20.0)
with col2:
    artifact_points = st.number_input("Artefatos", min_value=0.0, max_value=100.0, value=40.0)
with col3:
    activities_points = st.number_input("Atividades", min_value=0.0, max_value=100.0, value=40.0)

st.header("Configuração da simulação")
col4, col5, col6, col7 = st.columns(4)
with col4:
    num_sprints = st.number_input("Sprints", min_value=1, max_value=20, value=10)
with col5:
    weeks_per_sprint = st.number_input("Semanas por sprint", min_value=1, max_value=4, value=2)
with col6:
    target_cv = st.number_input("CV alvo (cenário controlado)", min_value=0.01, max_value=1.0, value=0.21)
with col7:
    random_seed = st.number_input("Seed aleatória", min_value=0, max_value=9999, value=42)

if st.button("Rodar Simulação"):
    weights = EvaluationWeights(
        exam_points=exam_points,
        artifact_points_total=artifact_points,
        activities_points_total=activities_points,
    )
    config = SimulationConfig(
        num_sprints=num_sprints,
        weeks_per_sprint=weeks_per_sprint,
        target_cv=target_cv,
        random_seed=random_seed,
    )

    students_df = build_students_dataframe(seed=random_seed)
    combined_df, _, comparison_df = run_all_scenarios(students_df, config=config, weights=weights)

    st.subheader("Resultados tabulares")
    st.dataframe(combined_df.head(50), use_container_width=True)

    summary_df = scenario_summary(combined_df)
    st.dataframe(summary_df, use_container_width=True)

    export_csv(combined_df, "examples/results_combined.csv")
    export_csv(comparison_df, "examples/results_comparison.csv")
    st.success("Resultados exportados para examples/results_*.csv")

    st.subheader("Gráficos")
    st.pyplot(plot_mean_score_by_sprint(combined_df))
    st.pyplot(plot_final_distribution(combined_df))
    st.pyplot(plot_factor_boxplot(combined_df))
    st.pyplot(plot_risk_heatmap(combined_df, scenario="free_variation"))
    st.pyplot(plot_status_stacked(summary_df))
    st.pyplot(plot_scenario_comparison(comparison_df))
