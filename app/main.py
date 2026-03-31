"""CLI entrypoint to run simulation quickly."""

from app.domain.schemas import EvaluationWeights, SimulationConfig
from app.services.analytics_service import export_csv, scenario_summary
from app.services.simulation_service import run_all_scenarios
from seed_data import build_students_dataframe, seed_database


def main() -> None:
    seed_database()
    students_df = build_students_dataframe()
    combined_df, _, comparison_df = run_all_scenarios(
        students_df, config=SimulationConfig(), weights=EvaluationWeights()
    )
    print(scenario_summary(combined_df))
    export_csv(combined_df, "examples/results_combined.csv")
    export_csv(comparison_df, "examples/results_comparison.csv")


if __name__ == "__main__":
    main()
