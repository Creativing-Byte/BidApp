using BidCalculator.Application.Services;
using BidCalculator.Core;
using Xunit;

namespace BidCalculator.Tests;

public class BidCalculatorServiceTests
{
    private readonly BidCalculatorService _svc = new();

    [Theory]
    [InlineData(398.00, VehicleType.Common, 39.80, 7.96, 5.00, 100.00, 550.76)]
    [InlineData(501.00, VehicleType.Common, 50.00, 10.02, 10.00, 100.00, 671.02)]
    [InlineData(57.00, VehicleType.Common, 10.00, 1.14, 5.00, 100.00, 173.14)]
    [InlineData(1800.00, VehicleType.Luxury, 180.00, 72.00, 15.00, 100.00, 2167.00)]
    [InlineData(1100.00, VehicleType.Common, 50.00, 22.00, 15.00, 100.00, 1287.00)]
    [InlineData(1000000.00, VehicleType.Luxury, 200.00, 40000.00, 20.00, 100.00, 1040320.00)]
    public void Calculates_Table_Cases(
        decimal basePrice, VehicleType type,
        decimal basic, decimal special, decimal assoc, decimal storage, decimal total)
    {
        var r = _svc.Calculate(basePrice, type);
        Assert.Equal(basic, r.BasicBuyerFee);
        Assert.Equal(special, r.SpecialSellerFee);
        Assert.Equal(assoc, r.AssociationFee);
        Assert.Equal(storage, r.StorageFee);
        Assert.Equal(total, r.Total);
    }

    [Theory]
    [InlineData(500, VehicleType.Common, 5)]
    [InlineData(1000, VehicleType.Common, 10)]
    [InlineData(3000, VehicleType.Common, 15)]
    [InlineData(3000.01, VehicleType.Common, 20)]
    public void Association_Boundaries(decimal basePrice, VehicleType type, decimal expectedAssoc)
    {
        var r = _svc.Calculate(basePrice, type);
        Assert.Equal(expectedAssoc, r.AssociationFee);
    }

    [Theory]
    [InlineData(1.00, VehicleType.Common, 5)]
    [InlineData(500.01, VehicleType.Common, 10)]
    [InlineData(1000.01, VehicleType.Common, 15)]
    public void Association_Additional_Boundaries(decimal basePrice, VehicleType type, decimal expectedAssoc)
    {
        var r = _svc.Calculate(basePrice, type);
        Assert.Equal(expectedAssoc, r.AssociationFee);
    }

    [Fact]
    public void Negative_Price_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _svc.Calculate(-1, VehicleType.Common));
    }

    [Fact]
    public void Luxury_MinClamp_On_BasicBuyerFee()
    {
        var r = _svc.Calculate(100m, VehicleType.Luxury);
        Assert.Equal(25m, r.BasicBuyerFee);
    }

    [Fact]
    public void BasicBuyerFee_Rounds_AwayFromZero()
    {
        var r = _svc.Calculate(100.05m, VehicleType.Common);
        Assert.Equal(10.01m, r.BasicBuyerFee);
        Assert.Equal(217.06m, r.Total);
    }

    [Fact]
    public void Invalid_VehicleType_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _svc.Calculate(100m, (VehicleType)999));
    }
}
