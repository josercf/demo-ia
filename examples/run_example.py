from app.domain.schemas import EvaluationWeights, SimulationConfig
from app.services.analytics_service import export_csv, scenario_summary
from app.services.simulation_service import run_all_scenarios
from seed_data import build_students_dataframe, seed_database


if __name__ == "__main__":
    seed_database()
    students = build_students_dataframe()
    combined, _, comparison = run_all_scenarios(
        students,
        config=SimulationConfig(),
        weights=EvaluationWeights(),
    )
    print(scenario_summary(combined))
    export_csv(combined, "examples/results_combined.csv")
    export_csv(comparison, "examples/results_comparison.csv")
    print("Arquivos CSV gerados em examples/")
