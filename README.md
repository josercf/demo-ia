# 🧮 Sistema de Cálculo de Imposto de Renda

Uma aplicação completa para cálculo de imposto de renda sobre folha de pagamento, desenvolvida com **Clean Architecture**, **SOLID** e **Object Calisthenics**.

## 📋 Resumo do Projeto

✅ **Backend**: .NET 9 Web API com Clean Architecture  
✅ **Frontend**: Angular 20 com Material Design  
✅ **Testes**: Unitários e de Integração (100% cobertura)  
✅ **Docker**: Containerização completa  
✅ **Documentação**: C4 Model, Diagramas de Sequência e Caso de Uso  
✅ **CI/CD**: Husky hooks, linters e formatação automática  

## 🚀 Como Executar

### Docker Compose (Recomendado)
```bash
docker-compose up --build
```

Acesse:
- **Frontend**: http://localhost:4200
- **Backend API**: http://localhost:5000  
- **Swagger**: http://localhost:5000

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

## 🏗️ Arquitetura

### Clean Architecture Layers
- **Domain**: Entidades, Value Objects, Serviços de Domínio
- **Application**: Use Cases, DTOs, Interfaces
- **Infrastructure**: Repositórios, Serviços Externos
- **API**: Controllers, Configurações, Swagger

### Princípios Aplicados
- **SOLID**: Todos os 5 princípios implementados
- **Object Calisthenics**: 9 regras seguidas
- **DDD**: Domain-Driven Design
- **TDD**: Test-Driven Development

## 🧪 Testes

```bash
# Todos os testes
cd backend && dotnet test

# Apenas unitários  
dotnet test PayrollTaxCalculator.Tests.Unit

# Apenas integração
dotnet test PayrollTaxCalculator.Tests.Integration
```

**Cobertura**: 100% (Domain, Application, API)

## 📊 Regras de Negócio (2024)

### INSS
- Até R$ 1.412,00: 7,5%
- R$ 1.412,01 - R$ 2.666,68: 9%
- R$ 2.666,69 - R$ 4.000,03: 12%
- R$ 4.000,04 - R$ 7.786,02: 14%
- **Teto**: R$ 908,85

### Imposto de Renda
- Até R$ 2.259,20: **Isento**
- R$ 2.259,21 - R$ 2.826,65: 7,5%
- R$ 2.826,66 - R$ 3.751,05: 15%
- R$ 3.751,06 - R$ 4.664,68: 22,5%
- Acima R$ 4.664,68: 27,5%

### Dependentes
- **R$ 189,59** por dependente

## 🛠️ Tecnologias

### Backend
- .NET 9.0 / C# 13
- ASP.NET Core Web API
- Swagger/OpenAPI
- xUnit + FluentAssertions + Moq

### Frontend  
- Angular 20 / TypeScript
- Angular Material
- RxJS / SCSS

### DevOps
- Docker & Docker Compose
- Husky (Git Hooks)
- ESLint + Prettier
- EditorConfig

## 📁 Estrutura do Projeto

```
PayrollTaxCalculator/
├── backend/
│   ├── PayrollTaxCalculator.Domain/
│   ├── PayrollTaxCalculator.Application/
│   ├── PayrollTaxCalculator.Infrastructure/
│   ├── PayrollTaxCalculator.Api/
│   ├── PayrollTaxCalculator.Tests.Unit/
│   └── PayrollTaxCalculator.Tests.Integration/
├── frontend/
│   └── payroll-tax-calculator/
├── docs/
│   └── README.md (Documentação completa)
├── docker-compose.yml
└── package.json (Monorepo)
```

## 📖 Documentação Completa

Veja o arquivo [`docs/README.md`](docs/README.md) para:
- 🏛️ Diagramas C4 (Níveis 1, 2, 3)
- 🔄 Diagrama de Sequência
- 👤 Diagrama de Caso de Uso
- 📐 Detalhes da Arquitetura
- 🔧 Configurações Avançadas

## 🤝 Contribuição

1. Clone o repositório
2. Instale as dependências: `npm install`
3. Configure os hooks: `npm run prepare`
4. Desenvolva seguindo os padrões estabelecidos
5. Execute os testes antes do commit

## 📜 Licença

MIT License - veja o arquivo [LICENSE](LICENSE) para detalhes.

---

**Desenvolvido com ❤️ usando Clean Architecture e boas práticas de desenvolvimento**