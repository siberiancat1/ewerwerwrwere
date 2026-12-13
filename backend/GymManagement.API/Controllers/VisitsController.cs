using GymManagement.API.DTOs;
using GymManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitsController : ControllerBase
{
    private readonly IVisitService _visitService;

    public VisitsController(IVisitService visitService)
    {
        _visitService = visitService;
    }

    /// <summary>
    /// Получить список посещений с фильтрацией и пагинацией
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<VisitDto>>> GetVisits(
        [FromQuery] Guid? membershipId = null,
        [FromQuery] Guid? clientId = null,
        [FromQuery] string? dateFrom = null,
        [FromQuery] string? dateTo = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 15)
    {
        var result = await _visitService.GetVisitsAsync(membershipId, clientId, dateFrom, dateTo, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Зарегистрировать посещение
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<VisitDto>> CreateVisit([FromBody] CreateVisitDto dto)
    {
        try
        {
            var visit = await _visitService.CreateVisitAsync(dto);
            return CreatedAtAction(nameof(GetVisits), new { membershipId = visit.MembershipId }, visit);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message, errors = new[] { ex.Message } });
        }
    }

    /// <summary>
    /// Удалить посещение (с восстановлением счётчика)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteVisit(Guid id)
    {
        try
        {
            await _visitService.DeleteVisitAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
