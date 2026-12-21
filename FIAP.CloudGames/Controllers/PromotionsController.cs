using FIAP.CloudGames.API.Attributes;
using FIAP.CloudGames.Application.DTOs.Promotion;
using FIAP.CloudGames.Application.Interfaces;
using FIAP.CloudGames.Application.Services;
using FIAP.CloudGames.Domain.Entities;
using FIAP.CloudGames.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FIAP.CloudGames.API.Controllers;


/// <summary>Promoções aplicadas ao preço dos jogos.</summary>
[ApiController]
[Route("api/[controller]")]
[IsAdmin]
public class PromotionsController : ControllerBase
{
    private readonly IPromotionService _promotionService;
    public PromotionsController(IPromotionService promotionService) => _promotionService = promotionService;

    /// <summary>Lista todas as promoções</summary>
    /// <remarks>
    /// **Regras**
    /// - Inclui promoções ativas e desativadas: primeiro as ativas e, em cada grupo, as mais recentes.
    /// </remarks>
    /// <response code="200">Promoções cadastradas.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PromotionListDto>), StatusCodes.Status200OK)]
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

    /// <summary>Cadastra uma promoção</summary>
    /// <remarks>
    /// **Regras**
    /// - O desconto deve estar entre 0 e 100.
    /// - A data final não pode ser anterior à inicial.
    /// - O jogo precisa estar cadastrado.
    /// - Um jogo pode ter várias promoções; vale a de maior desconto entre as vigentes.
    /// </remarks>
    /// <param name="promotionDto">Dados da promoção.</param>
    /// <response code="204">Promoção cadastrada.</response>
    /// <response code="400">Dados inválidos ou jogo não encontrado.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors =
        [
            Promotion.InvalidDiscountMessage,
            Promotion.InvalidPeriodMessage
        ],
        BusinessErrors = [PromotionService.GameNotFoundMessage])]
    public IActionResult CreatePromotion([FromBody] CreatePromotionDto promotionDto)
    {
        Result result = _promotionService.CreatePromotion(promotionDto);
        if (!result.IsSuccess)
            return BadRequest(result);

        return NoContent();
    }

    /// <summary>Atualiza uma promoção</summary>
    /// <remarks>
    /// **Regras**
    /// - Atualização completa: todos os campos são substituídos.
    /// - Valem as mesmas regras do cadastro.
    /// - Não reativa uma promoção desativada.
    /// </remarks>
    /// <param name="promotionDto">Novos dados da promoção.</param>
    /// <param name="id">Identificador da promoção.</param>
    /// <response code="204">Promoção atualizada.</response>
    /// <response code="400">Dados inválidos, ou promoção ou jogo não encontrado.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors =
        [
            Promotion.InvalidDiscountMessage,
            Promotion.InvalidPeriodMessage,
            ProducesErrorAttribute.InvalidIdExample
        ],
        BusinessErrors =
        [
            PromotionService.PromotionNotFoundMessage,
            PromotionService.GameNotFoundMessage
        ])]
    public IActionResult UpdatePromotion([FromBody]UpdatePromotionDto promotionDto, Guid id)
    {
        Result result = _promotionService.UpdatePromotion(id, promotionDto);
        if (!result.IsSuccess)
            return BadRequest(result);

        return NoContent();
    }

    /// <summary>Desativa uma promoção</summary>
    /// <remarks>
    /// **Regras**
    /// - Exclusão lógica: o registro é mantido, mas o desconto deixa de ser aplicado imediatamente.
    /// - Preços já registrados nas bibliotecas não mudam.
    /// </remarks>
    /// <param name="id">Identificador da promoção.</param>
    /// <response code="204">Promoção desativada.</response>
    /// <response code="400">Identificador inválido ou promoção não encontrada.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesError(StatusCodes.Status400BadRequest,
        ValidationErrors = [ProducesErrorAttribute.InvalidIdExample],
        BusinessErrors = ["Promoção com ID c56a4180-65aa-42ec-a945-5fd21dec0538 não encontrada."])]
    public IActionResult DeletePromotion(Guid id)
    {
        Result result = _promotionService.DesactivePromotion(id);
        if (!result.IsSuccess)
            return BadRequest(result);

        return NoContent();
    }

}
