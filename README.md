# MVP - Simulador Acadêmico de Desempenho Estudantil

MVP em **Python 3.11+** com simulação de eventos discretos (SimPy), persistência em SQLite (SQLAlchemy), análises com Pandas e visualização via Streamlit.

## Estrutura

```text
app/
  api_or_ui/
  data/
  domain/
  services/
  simulation/
  visualization/
docs/
examples/
tests/
seed_data.py
requirements.txt
```

## Funcionalidades do MVP

- Cadastro base via seed (turma, alunos, grupos, timeline, pesos)
- Simulação temporal de 10 sprints x 2 semanas (configurável)
- Regra obrigatória de artefato individual:
  - `nota_individual_artefato = nota_grupo_artefato * fator_individual_contribuicao`
- Perfis de evolução:
  - `estavel_alto`, `estavel_medio`, `estavel_baixo`, `crescimento_gradual`, `queda_engajamento`, `volatil`
- Cenários:
  - `free_variation`
  - `cv21_controlled` (controle para CV ~ 21%)
- Cálculo de nota acumulada, projeção final, classificação
- Exportação de resultados para CSV
- Gráficos solicitados com Matplotlib/Seaborn

## Como rodar

### 1) Instalar dependências

```bash
python -m venv .venv
source .venv/bin/activate
pip install -r requirements.txt
```

### 2) Seed inicial

```bash
python seed_data.py
```

### 3) Executar exemplo de simulação (gera CSV)

```bash
python examples/run_example.py
```

Arquivos gerados:
- `examples/results_combined.csv`
- `examples/results_comparison.csv`

### 4) Interface Streamlit

```bash
streamlit run app/api_or_ui/streamlit_app.py
```

## Testes

```bash
pytest -q
```

## Limitações atuais

- Cadastro avançado ainda é simplificado (seed + controles básicos no Streamlit).
- Persistência dos resultados de simulação em `SimulationRun` e `ScenarioResult` ainda pode ser expandida.
- Não há autenticação/controle de acesso.

## Próximos passos recomendados

1. Adicionar CRUD completo para Course/Module/Classroom/Student/Group no Streamlit.
2. Persistir completamente cada execução por cenário no banco.
3. Criar API REST (FastAPI) para separar UI da lógica de domínio.
4. Adicionar validações de negócio mais robustas e migrações (Alembic).
5. Cobrir mais casos de teste, incluindo integração com banco real.
