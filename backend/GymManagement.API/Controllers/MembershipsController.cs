using GymManagement.API.DTOs;
using GymManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembershipsController : ControllerBase
{
    private readonly IMembershipService _membershipService;

    public MembershipsController(IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    /// <summary>
    /// Получить список абонементов с фильтрацией и пагинацией
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<MembershipDto>>> GetMemberships(
        [FromQuery] Guid? clientId = null,
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _membershipService.GetMembershipsAsync(clientId, status, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Получить абонемент по ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MembershipDto>> GetMembership(Guid id)
    {
        var membership = await _membershipService.GetMembershipByIdAsync(id);
        if (membership == null)
            return NotFound(new { message = $"Абонемент с ID {id} не найден" });
        return Ok(membership);
    }

    /// <summary>
    /// Создать новый абонемент
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<MembershipDto>> CreateMembership([FromBody] CreateMembershipDto dto)
    {
        try
        {
            var membership = await _membershipService.CreateMembershipAsync(dto);
            return CreatedAtAction(nameof(GetMembership), new { id = membership.Id }, membership);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Продлить абонемент
    /// </summary>
    [HttpPost("renew")]
    public async Task<ActionResult<MembershipDto>> RenewMembership([FromBody] RenewMembershipDto dto)
    {
        try
        {
            var membership = await _membershipService.RenewMembershipAsync(dto);
            return Ok(membership);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Заморозить абонемент
    /// </summary>
    [HttpPost("{id}/freeze")]
    public async Task<ActionResult<MembershipDto>> FreezeMembership(Guid id)
    {
        try
        {
            var membership = await _membershipService.FreezeMembershipAsync(id);
            return Ok(membership);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Разморозить абонемент
    /// </summary>
    [HttpPost("{id}/unfreeze")]
    public async Task<ActionResult<MembershipDto>> UnfreezeMembership(Guid id)
    {
        try
        {
            var membership = await _membershipService.UnfreezeMembershipAsync(id);
            return Ok(membership);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
