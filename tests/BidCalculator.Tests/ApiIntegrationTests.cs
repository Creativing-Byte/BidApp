using System.Net;
using System.Net.Http.Json;
using BidCalculator.Api;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BidCalculator.Tests;

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly Xunit.Abstractions.ITestOutputHelper _output;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory, Xunit.Abstractions.ITestOutputHelper output)
    {
        _factory = factory.WithWebHostBuilder(_ => { });
        _output = output;
    }

    private sealed record BidRequestDto(decimal BasePrice, string VehicleType);

    private sealed record BidResponseDto(
        decimal BasePrice,
        string VehicleType,
        decimal BasicBuyerFee,
        decimal SpecialSellerFee,
        decimal AssociationFee,
        decimal StorageFee,
        decimal Total);

    [Fact]
    public async Task Calculate_Returns200_AndExpectedPayload()
    {
        var client = _factory.CreateClient();
        var req = new BidRequestDto(398.00m, "Common");

        var resp = await client.PostAsJsonAsync("/api/Bids/calculate", req);
        if (resp.StatusCode != HttpStatusCode.OK)
        {
            var body = await resp.Content.ReadAsStringAsync();
            _output.WriteLine(body);
        }
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);

        var dto = await resp.Content.ReadFromJsonAsync<BidResponseDto>();
        Assert.NotNull(dto);
        Assert.Equal(398.00m, dto!.BasePrice);
        Assert.Equal("Common", dto.VehicleType);
        Assert.Equal(39.80m, dto.BasicBuyerFee);
        Assert.Equal(7.96m, dto.SpecialSellerFee);
        Assert.Equal(5.00m, dto.AssociationFee);
        Assert.Equal(100.00m, dto.StorageFee);
        Assert.Equal(550.76m, dto.Total);
    }

    [Fact]
    public async Task Calculate_Returns400_WhenBasePriceOutOfRange()
    {
        var client = _factory.CreateClient();
        var req = new BidRequestDto(0.0m, "Common");

        var resp = await client.PostAsJsonAsync("/api/Bids/calculate", req);
        if (resp.StatusCode != HttpStatusCode.BadRequest)
        {
            var body = await resp.Content.ReadAsStringAsync();
            _output.WriteLine(body);
        }
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Calculate_Returns400_WhenEnumIsInvalid()
    {
        var client = _factory.CreateClient();
        var req = new BidRequestDto(100m, "Invalid");

        var resp = await client.PostAsJsonAsync("/api/Bids/calculate", req);
        if (resp.StatusCode != HttpStatusCode.BadRequest)
        {
            var body = await resp.Content.ReadAsStringAsync();
            _output.WriteLine(body);
        }
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}

