# Documentação do Sistema de Cálculo de Imposto de Renda

## Visão Geral
Sistema para cálculo de imposto de renda sobre folha de pagamento, desenvolvido com arquitetura Clean Architecture, seguindo princípios SOLID e Object Calisthenics.

## Diagramas C4

### Nível 1 - Contexto do Sistema

```mermaid
C4Context
    title Sistema de Cálculo de Imposto de Renda - Contexto

    Person(user, "Usuário", "Funcionário RH ou Contador")
    System(taxCalc, "Sistema de Cálculo IR", "Calcula imposto de renda sobre folha de pagamento")
    
    Rel(user, taxCalc, "Usa", "HTTPS")
    
    UpdateLayoutConfig($c4ShapeInRow="2", $c4BoundaryInRow="1")
```

### Nível 2 - Container

```mermaid
C4Container
    title Sistema de Cálculo de Imposto de Renda - Containers

    Person(user, "Usuário", "Funcionário RH ou Contador")
    
    System_Boundary(taxSystem, "Sistema de Cálculo IR") {
        Container(webApp, "Aplicação Web", "Angular 20", "Interface do usuário para entrada de dados e visualização de resultados")
        Container(apiApp, "API REST", ".NET 9, C#", "Processa cálculos de impostos e aplica regras de negócio")
        ContainerDb(cache, "Cache", "Memory Cache", "Armazena cálculos temporariamente")
    }
    
    Rel(user, webApp, "Acessa", "HTTPS")
    Rel(webApp, apiApp, "Chama", "HTTP/JSON")
    Rel(apiApp, cache, "Lê/Escreve", "In-Memory")
    
    UpdateLayoutConfig($c4ShapeInRow="3", $c4BoundaryInRow="1")
```

### Nível 3 - Componente

```mermaid
C4Component
    title API REST - Componentes

    Container_Boundary(api, "API REST") {
        Component(controller, "IncomeTaxController", "Controller", "Endpoint REST para cálculo de IR")
        Component(useCase, "CalculateIncomeTaxUseCase", "Use Case", "Orquestra o cálculo de imposto")
        Component(calculator, "IncomeTaxCalculator", "Domain Service", "Implementa regras de cálculo de IR e INSS")
        Component(entities, "Domain Entities", "Entities", "Employee, IncomeTaxCalculation, Money, CPF")
        Component(dto, "DTOs", "Data Transfer", "Objetos de transferência de dados")
    }
    
    Rel(controller, useCase, "Usa")
    Rel(useCase, calculator, "Usa")
    Rel(calculator, entities, "Manipula")
    Rel(useCase, dto, "Transforma")
    Rel(controller, dto, "Retorna")
    
    UpdateLayoutConfig($c4ShapeInRow="3", $c4BoundaryInRow="1")
```

## Diagrama de Sequência

```mermaid
sequenceDiagram
    participant U as Usuário
    participant W as Web App
    participant A as API REST
    participant UC as UseCase
    participant C as Calculator
    participant D as Domain

    U->>W: Preenche formulário
    W->>W: Valida campos
    W->>A: POST /api/incometax/calculate
    A->>UC: ExecuteAsync(request)
    UC->>D: Cpf.From(cpf)
    D-->>UC: Cpf válido
    UC->>D: Money.From(salary)
    D-->>UC: Money válido
    UC->>D: Employee.Create()
    D-->>UC: Employee
    UC->>C: Calculate(employee)
    C->>C: CalculateInss()
    C->>C: CalculateDependentsDeduction()
    C->>C: CalculateTaxableIncome()
    C->>C: GetIncomeTaxBracket()
    C->>C: CalculateIncomeTax()
    C->>C: CalculateNetSalary()
    C->>D: IncomeTaxCalculation.Create()
    D-->>C: IncomeTaxCalculation
    C-->>UC: IncomeTaxCalculation
    UC->>UC: MapToDto()
    UC-->>A: CalculateIncomeTaxResponse
    A-->>W: HTTP 200 + JSON
    W->>W: Exibe resultado
    W-->>U: Mostra cálculo detalhado
```

## Diagrama de Caso de Uso

```mermaid
graph TB
    subgraph "Sistema de Cálculo de IR"
        UC1[Calcular Imposto de Renda]
        UC2[Validar CPF]
        UC3[Calcular INSS]
        UC4[Calcular Dedução Dependentes]
        UC5[Determinar Alíquota IR]
        UC6[Calcular Salário Líquido]
        UC7[Exportar Resultado]
        UC8[Limpar Formulário]
    end
    
    User[Usuário RH/Contador]
    
    User --> UC1
    UC1 --> UC2
    UC1 --> UC3
    UC1 --> UC4
    UC1 --> UC5
    UC1 --> UC6
    User --> UC7
    User --> UC8
    
    style User fill:#e1f5fe
    style UC1 fill:#fff9c4
    style UC2 fill:#fff9c4
    style UC3 fill:#fff9c4
    style UC4 fill:#fff9c4
    style UC5 fill:#fff9c4
    style UC6 fill:#fff9c4
    style UC7 fill:#fff9c4
    style UC8 fill:#fff9c4
```

## Arquitetura

### Clean Architecture Layers

1. **Domain Layer** (`PayrollTaxCalculator.Domain`)
   - Entities: Employee, Dependent, IncomeTaxCalculation
   - Value Objects: Money, Cpf
   - Domain Services: IncomeTaxCalculator
   - Interfaces: IIncomeTaxCalculator

2. **Application Layer** (`PayrollTaxCalculator.Application`)
   - Use Cases: CalculateIncomeTaxUseCase
   - DTOs: EmployeeDto, IncomeTaxCalculationDto
   - Interfaces: ICalculateIncomeTaxUseCase

3. **Infrastructure Layer** (`PayrollTaxCalculator.Infrastructure`)
   - Implementações de repositórios (futuro)
   - Serviços externos (futuro)

4. **API Layer** (`PayrollTaxCalculator.Api`)
   - Controllers: IncomeTaxController
   - Configuração de DI
   - Swagger/OpenAPI

## Tecnologias Utilizadas

### Backend
- .NET 9.0
- C# 13
- ASP.NET Core Web API
- Swagger/OpenAPI
- xUnit (Testes)
- FluentAssertions
- Moq

### Frontend
- Angular 20
- TypeScript
- Angular Material
- RxJS
- SCSS

### DevOps
- Docker
- Docker Compose
- Git
- Husky (pre-commit hooks)

## Regras de Negócio

### Cálculo INSS (2024)
- Até R$ 1.412,00: 7,5%
- De R$ 1.412,01 até R$ 2.666,68: 9%
- De R$ 2.666,69 até R$ 4.000,03: 12%
- De R$ 4.000,04 até R$ 7.786,02: 14%
- Teto máximo: R$ 908,85

### Cálculo IR (2024)
- Até R$ 2.259,20: Isento
- De R$ 2.259,21 até R$ 2.826,65: 7,5% (parcela a deduzir: R$ 169,44)
- De R$ 2.826,66 até R$ 3.751,05: 15% (parcela a deduzir: R$ 381,44)
- De R$ 3.751,06 até R$ 4.664,68: 22,5% (parcela a deduzir: R$ 662,77)
- Acima de R$ 4.664,68: 27,5% (parcela a deduzir: R$ 896,00)

### Dedução por Dependente
- R$ 189,59 por dependente

## Princípios Aplicados

### SOLID
- **S**ingle Responsibility: Cada classe tem uma única responsabilidade
- **O**pen/Closed: Classes abertas para extensão, fechadas para modificação
- **L**iskov Substitution: Subtipos substituíveis por seus tipos base
- **I**nterface Segregation: Interfaces específicas e coesas
- **D**ependency Inversion: Dependências de abstrações, não implementações

### Object Calisthenics
1. Um nível de indentação por método
2. Não use ELSE
3. Encapsule primitivos e strings
4. First class collections
5. Um ponto por linha
6. Não abrevie
7. Mantenha entidades pequenas
8. Não mais que 2 variáveis de instância por classe
9. Não use getters/setters

## Como Executar

### Desenvolvimento Local

#### Backend
```bash
cd backend
dotnet restore
dotnet build
dotnet test
dotnet run --project PayrollTaxCalculator.Api
```

#### Frontend
```bash
cd frontend/payroll-tax-calculator
npm install
npm start
```

### Docker Compose
```bash
docker-compose up --build
```

Acesse:
- Frontend: http://localhost:4200
- Backend API: http://localhost:5000
- Swagger: http://localhost:5000

## Testes

### Testes Unitários
```bash
cd backend
dotnet test PayrollTaxCalculator.Tests.Unit
```

### Testes de Integração
```bash
cd backend
dotnet test PayrollTaxCalculator.Tests.Integration
```

### Cobertura de Testes
- Domain Layer: 100%
- Application Layer: 100%
- API Layer: 100%

## CI/CD

### Pre-commit Hooks (Husky)
- Linting de código C#
- Linting de código TypeScript
- Formatação de código
- Execução de testes unitários

### Build Pipeline
1. Restore dependencies
2. Build solution
3. Run tests
4. Build Docker images
5. Push to registry

## Melhorias Futuras

1. Adicionar banco de dados para persistência
2. Implementar cache distribuído
3. Adicionar autenticação e autorização
4. Criar endpoint para exportação (PDF/Excel)
5. Adicionar cálculo de outros impostos
6. Implementar histórico de cálculos
7. Adicionar multi-tenancy
8. Implementar fila para processamento assíncrono
9. Adicionar monitoramento e logging estruturado
10. Implementar API Gateway