"""Evolution rules for individual contribution factors."""

from __future__ import annotations

import random

import numpy as np

from app.services.calculation_service import coefficient_of_variation


def evolve_factor(profile: str, sprint: int, current: float, rng: random.Random) -> float:
    """Evolves contribution factor according to student profile."""
    noise = rng.uniform(-0.04, 0.04)
    if profile == "estavel_alto":
        base = 0.9 + noise
    elif profile == "estavel_medio":
        base = 0.7 + noise
    elif profile == "estavel_baixo":
        base = 0.45 + noise
    elif profile == "crescimento_gradual":
        base = min(1.0, current + 0.03 + noise)
    elif profile == "queda_engajamento":
        base = max(0.2, current - 0.03 + noise)
    elif profile == "volatil":
        base = current + rng.uniform(-0.2, 0.2)
    else:
        base = current + noise
    return float(np.clip(base, 0.0, 1.0))


def control_cv_to_target(values: list[float], target_cv: float) -> list[float]:
    """Adjust factor distribution to move CV close to target while keeping [0,1]."""
    arr = np.array(values, dtype=float)
    mean = np.mean(arr)
    if mean <= 0:
        return list(arr)

    current_cv = coefficient_of_variation(arr)
    if current_cv == 0:
        spread = mean * target_cv
        adjusted = np.clip(mean + np.linspace(-spread, spread, len(arr)), 0.0, 1.0)
        return list(adjusted)

    scale = target_cv / current_cv
    adjusted = mean + (arr - mean) * scale
    adjusted = np.clip(adjusted, 0.0, 1.0)
    return list(adjusted)
