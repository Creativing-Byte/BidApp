using BidCalculator.Api.Models;
using BidCalculator.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace BidCalculator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BidsController : ControllerBase
{
    private readonly IFeeCalculator _calculator;
    public BidsController(IFeeCalculator calculator) => _calculator = calculator;

    [HttpPost("calculate")]
    [ProducesResponseType(typeof(BidResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<BidResponseDto> Calculate([FromBody] BidRequestDto dto)
    {
        var result = _calculator.Calculate(dto.BasePrice, dto.VehicleType);

        return Ok(new BidResponseDto
        {
            BasePrice = result.BasePrice,
            VehicleType = result.VehicleType,
            BasicBuyerFee = result.BasicBuyerFee,
            SpecialSellerFee = result.SpecialSellerFee,
            AssociationFee = result.AssociationFee,
            StorageFee = result.StorageFee,
            Total = result.Total
        });
    }
}
