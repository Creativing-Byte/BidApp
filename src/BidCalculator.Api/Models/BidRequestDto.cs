using System.ComponentModel.DataAnnotations;
using BidCalculator.Core;

namespace BidCalculator.Api.Models;

public sealed class BidRequestDto
{
    [Range(0.01, 100000000000000, ErrorMessage = "BasePrice must be between 0.01 and 100000000000000.")]
    public decimal BasePrice { get; set; }

    [Required(ErrorMessage = "VehicleType is required.")]
    public VehicleType VehicleType { get; set; }
}
