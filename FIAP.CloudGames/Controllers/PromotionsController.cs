using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.Application.DTOs.Promotion;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.CloudGames.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[IsAdmin]
public class PromotionsController : ControllerBase
{
    private readonly IPromotionService _promotionService;
    public PromotionsController(IPromotionService promotionService) => _promotionService = promotionService;

    /// <summary>Retorna todas as promoções.</summary>
    /// <response code="400">Falha retornada pelo serviço.</response>
    [HttpGet]
    public async Task<IActionResult> GetAllPromotions(CancellationToken ct)
    {
        ResultList<PromotionListDto> result = await _promotionService.GetAllPromotionsAsync(ct);

        return result.IsSuccess ? Ok(result.Value) : BadRequest(result);
    }

    //[HttpGet("{id}")]
    //public IActionResult GetPromotionById(int id)
    //{
    //    return Ok($"Promotion details for ID: {id}");
    //}

    /// <summary>Cria uma promoção.</summary>
    /// <response code="201">Criou.</response>
    /// <response code="204">No content.</response>
    /// <response code="400">Falha retornada pelo serviço.</response>
    [HttpPost]
    public IActionResult CreatePromotion([FromBody] CreatePromotionDto promotionDto)
    {
        Result result = _promotionService.CreatePromotion(promotionDto);
        if (!result.IsSuccess)
            return BadRequest(result);

        return NoContent();
    }

    /// <summary>Atualiza uma promoção.</summary>
    /// <response code="204">No content.</response>
    /// <response code="400">Falha retornada pelo serviço.</response>
    [HttpPut("{id}")]
    public IActionResult UpdatePromotion([FromBody]UpdatePromotionDto promotionDto, Guid id)
    {
        Result result = _promotionService.UpdatePromotion(id, promotionDto);
        if (!result.IsSuccess)
            return BadRequest(result);

        return NoContent();
    }

    /// <summary>Deleta uma promoção.</summary>
    /// <response code="204">No content.</response>
    /// <response code="400">Falha retornada pelo serviço.</response>
    [HttpDelete("{id}")]
    public IActionResult DeletePromotion(Guid id)
    {
        Result result = _promotionService.DesactivePromotion(id);
        if (!result.IsSuccess)
            return BadRequest(result);

        return NoContent();
    }

}
