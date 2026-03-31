import random

from app.domain.schemas import EvaluationWeights, SimulationConfig
from app.services.calculation_service import coefficient_of_variation
from app.services.contribution_service import control_cv_to_target, evolve_factor
from app.services.simulation_service import run_all_scenarios
from seed_data import build_students_dataframe, seed_database


def test_evolution_factor_bounds():
    rng = random.Random(42)
    factor = evolve_factor("volatil", sprint=1, current=0.6, rng=rng)
    assert 0.0 <= factor <= 1.0


def test_cv_control_near_target():
    values = [0.2, 0.4, 0.9, 0.7, 0.5, 0.8]
    adjusted = control_cv_to_target(values, target_cv=0.21)
    cv = coefficient_of_variation(adjusted)
    assert abs(cv - 0.21) < 0.08


def test_generate_results_per_scenario():
    db_url = "sqlite:///test_sim.db"
    seed_database(db_url=db_url)
    students = build_students_dataframe(db_url=db_url)
    combined, free_df, comparison = run_all_scenarios(
        students,
        config=SimulationConfig(random_seed=123),
        weights=EvaluationWeights(),
    )
    assert set(combined["scenario"].unique()) == {"free_variation", "cv21_controlled"}
    assert len(free_df) > 0
    assert len(comparison) == students["student_id"].nunique()
