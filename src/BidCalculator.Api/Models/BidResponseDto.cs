using BidCalculator.Core;

namespace BidCalculator.Api.Models;

public sealed class BidResponseDto
{
    public decimal BasePrice { get; init; }
    public VehicleType VehicleType { get; init; }
    public decimal BasicBuyerFee { get; init; }
    public decimal SpecialSellerFee { get; init; }
    public decimal AssociationFee { get; init; }
    public decimal StorageFee { get; init; }
    public decimal Total { get; init; }
}
