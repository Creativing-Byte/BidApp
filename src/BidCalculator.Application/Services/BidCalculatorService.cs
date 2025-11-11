using BidCalculator.Application.Interfaces;
using BidCalculator.Core;

namespace BidCalculator.Application.Services;

public sealed class BidCalculatorService : IFeeCalculator
{
    private const decimal BasicBuyerRate = 0.10m;
    private const decimal StorageFeeFixed = 100m;

    public BidCalculationResult Calculate(decimal basePrice, VehicleType vehicleType)
    {
        if (basePrice < 0) throw new ArgumentOutOfRangeException(nameof(basePrice));

        var basicBuyerFee = CalculateBasicBuyerFee(basePrice, vehicleType);
        var specialSellerFee = CalculateSpecialSellerFee(basePrice, vehicleType);
        var associationFee = CalculateAssociationFee(basePrice);
        var storageFee = StorageFeeFixed;

        var total = basePrice + basicBuyerFee + specialSellerFee + associationFee + storageFee;

        return new BidCalculationResult(
            Round2(basePrice),
            vehicleType,
            Round2(basicBuyerFee),
            Round2(specialSellerFee),
            Round2(associationFee),
            Round2(storageFee),
            Round2(total)
        );
    }

    private static decimal CalculateBasicBuyerFee(decimal price, VehicleType type)
    {
        var raw = price * BasicBuyerRate;
        return type switch
        {
            VehicleType.Common => Clamp(raw, 10m, 50m),
            VehicleType.Luxury => Clamp(raw, 25m, 200m),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }

    private static decimal CalculateSpecialSellerFee(decimal price, VehicleType type)
    {
        var rate = type == VehicleType.Common ? 0.02m : 0.04m;
        return price * rate;
    }

    private static decimal CalculateAssociationFee(decimal price)
    {
        if (price <= 500m) return 5m;
        if (price <= 1000m) return 10m;
        if (price <= 3000m) return 15m;
        return 20m;
    }

    private static decimal Clamp(decimal value, decimal min, decimal max)
        => Math.Min(Math.Max(value, min), max);

    private static decimal Round2(decimal value)
        => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
