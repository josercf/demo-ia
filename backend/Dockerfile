# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY PayrollTaxCalculator.sln .
COPY PayrollTaxCalculator.Domain/*.csproj ./PayrollTaxCalculator.Domain/
COPY PayrollTaxCalculator.Application/*.csproj ./PayrollTaxCalculator.Application/
COPY PayrollTaxCalculator.Infrastructure/*.csproj ./PayrollTaxCalculator.Infrastructure/
COPY PayrollTaxCalculator.Api/*.csproj ./PayrollTaxCalculator.Api/
COPY PayrollTaxCalculator.Tests.Unit/*.csproj ./PayrollTaxCalculator.Tests.Unit/
COPY PayrollTaxCalculator.Tests.Integration/*.csproj ./PayrollTaxCalculator.Tests.Integration/

RUN dotnet restore

# Copy all files and build
COPY . .
RUN dotnet build -c Release --no-restore

# Run tests
RUN dotnet test -c Release --no-build --verbosity normal

# Publish
RUN dotnet publish PayrollTaxCalculator.Api/PayrollTaxCalculator.Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PayrollTaxCalculator.Api.dll"]