using System.Net;
using System.Net.Http.Json;
using CdbCalculator.Api.Contracts.Requests;
using CdbCalculator.Api.Contracts.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CdbCalculator.Tests.Api;

public sealed class CdbControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _httpClient;

    public CdbControllerTests(WebApplicationFactory<Program> factory)
    {
        _httpClient = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost"),
        });
    }

    [Fact]
    public async Task CalculateShouldReturnExpectedAmounts()
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "/api/cdb/calculate",
            new { initialValue = 1000m, months = 12 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<CalculateCdbResponse>();

        Assert.NotNull(payload);
        Assert.Equal(1123.08m, payload.GrossAmount);
        Assert.Equal(1098.47m, payload.NetAmount);
    }

    [Fact]
    public async Task CalculateShouldReturnExpectedAmountsForDecimalInput()
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "/api/cdb/calculate",
            new { initialValue = 1234.56m, months = 7 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<CalculateCdbResponse>();

        Assert.NotNull(payload);
        Assert.Equal(1321.05m, payload.GrossAmount);
        Assert.Equal(1303.75m, payload.NetAmount);
    }

    [Fact]
    public async Task CalculateShouldReturnValidationProblemForInvalidInput()
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "/api/cdb/calculate",
            new { initialValue = 0m, months = 1 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(payload);
        Assert.Contains(nameof(CalculateCdbRequest.InitialValue), payload.Errors.Keys);
        Assert.Contains(nameof(CalculateCdbRequest.Months), payload.Errors.Keys);
    }
}
