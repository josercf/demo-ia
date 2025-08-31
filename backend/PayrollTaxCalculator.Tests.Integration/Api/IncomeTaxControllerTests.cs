using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using PayrollTaxCalculator.Application.UseCases.CalculateIncomeTax;

namespace PayrollTaxCalculator.Tests.Integration.Api;

public sealed class IncomeTaxControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public IncomeTaxControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    [Fact]
    public async Task Calculate_ShouldReturnOk_WhenRequestIsValid()
    {
        var request = new CalculateIncomeTaxRequest
        {
            Name = "John Doe",
            Cpf = "12345678909",
            GrossSalary = 5000m,
            NumberOfDependents = 2
        };

        var response = await _client.PostAsJsonAsync("/api/incometax/calculate", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeEmpty();

        var result = JsonSerializer.Deserialize<CalculateIncomeTaxResponse>(content, _jsonOptions);
        result.Should().NotBeNull();
        result!.Calculation.Should().NotBeNull();
        result.Calculation.GrossSalary.Should().Be(5000m);
        result.Calculation.Employee.Name.Should().Be("John Doe");
        result.Calculation.Employee.NumberOfDependents.Should().Be(2);
        result.Calculation.NetSalary.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Calculate_ShouldReturnBadRequest_WhenCpfIsInvalid()
    {
        var request = new CalculateIncomeTaxRequest
        {
            Name = "John Doe",
            Cpf = "12345678900",
            GrossSalary = 5000m,
            NumberOfDependents = 0
        };

        var response = await _client.PostAsJsonAsync("/api/incometax/calculate", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Invalid CPF");
    }

    [Fact]
    public async Task Calculate_ShouldReturnBadRequest_WhenSalaryIsNegative()
    {
        var request = new CalculateIncomeTaxRequest
        {
            Name = "John Doe",
            Cpf = "12345678909",
            GrossSalary = -1000m,
            NumberOfDependents = 0
        };

        var response = await _client.PostAsJsonAsync("/api/incometax/calculate", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Amount cannot be negative");
    }

    [Theory]
    [InlineData("", "12345678909", 5000, 0)]
    [InlineData(null, "12345678909", 5000, 0)]
    [InlineData("John Doe", "", 5000, 0)]
    [InlineData("John Doe", null, 5000, 0)]
    public async Task Calculate_ShouldReturnBadRequest_WhenRequiredFieldsAreMissing(
        string? name, string? cpf, decimal salary, int dependents)
    {
        var request = new
        {
            Name = name,
            Cpf = cpf,
            GrossSalary = salary,
            NumberOfDependents = dependents
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/incometax/calculate", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Calculate_ShouldReturnBadRequest_WhenNumberOfDependentsIsNegative()
    {
        var request = new CalculateIncomeTaxRequest
        {
            Name = "John Doe",
            Cpf = "12345678909",
            GrossSalary = 5000m,
            NumberOfDependents = -1
        };

        var response = await _client.PostAsJsonAsync("/api/incometax/calculate", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Number of dependents cannot be negative");
    }

    [Theory]
    [InlineData(1500, 0, 1386.18)]
    [InlineData(3000, 0, 2705.03)]
    [InlineData(5000, 0, 4135.68)]
    [InlineData(10000, 0, 7487.08)]
    public async Task Calculate_ShouldReturnCorrectNetSalary(
        decimal grossSalary, int dependents, decimal expectedNetSalary)
    {
        var request = new CalculateIncomeTaxRequest
        {
            Name = "Test Employee",
            Cpf = "12345678909",
            GrossSalary = grossSalary,
            NumberOfDependents = dependents
        };

        var response = await _client.PostAsJsonAsync("/api/incometax/calculate", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<CalculateIncomeTaxResponse>(content, _jsonOptions);

        result!.Calculation.NetSalary.Should().BeApproximately(expectedNetSalary, 0.01m);
    }
}
