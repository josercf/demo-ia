"""Domain DTOs and config types."""

from dataclasses import dataclass


@dataclass(slots=True)
class EvaluationWeights:
    exam_points: float = 20.0
    artifact_points_total: float = 40.0
    activities_points_total: float = 40.0

    def validate(self) -> None:
        total = self.exam_points + self.artifact_points_total + self.activities_points_total
        if abs(total - 100.0) > 1e-6:
            raise ValueError(f"A soma dos pesos deve fechar em 100. Recebido: {total}")


@dataclass(slots=True)
class SimulationConfig:
    num_sprints: int = 10
    weeks_per_sprint: int = 2
    target_cv: float = 0.21
    random_seed: int = 42


PROFILE_TYPES = [
    "estavel_alto",
    "estavel_medio",
    "estavel_baixo",
    "crescimento_gradual",
    "queda_engajamento",
    "volatil",
]
