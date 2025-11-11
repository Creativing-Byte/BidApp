using BidCalculator.Core;

namespace BidCalculator.Application.Interfaces;

public interface IFeeCalculator
{
    BidCalculationResult Calculate(decimal basePrice, VehicleType vehicleType);
}

public sealed record BidCalculationResult(
    decimal BasePrice,
    VehicleType VehicleType,
    decimal BasicBuyerFee,
    decimal SpecialSellerFee,
    decimal AssociationFee,
    decimal StorageFee,
    decimal Total
);
