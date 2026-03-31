import pytest

from app.services.calculation_service import (
    calculate_individual_artifact_score,
    classify_student,
    coefficient_of_variation,
)


def test_individual_artifact_score():
    assert calculate_individual_artifact_score(8.0, 1.0) == pytest.approx(8.0)
    assert calculate_individual_artifact_score(8.0, 0.5) == pytest.approx(4.0)


def test_coefficient_of_variation():
    values = [0.5, 0.6, 0.7, 0.8]
    cv = coefficient_of_variation(values)
    assert 0 < cv < 1


def test_classification():
    assert classify_student(72) == "aprovado"
    assert classify_student(55) == "recuperacao"
    assert classify_student(32) == "reprovado"
