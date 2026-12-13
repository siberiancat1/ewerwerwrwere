using GymManagement.API.DTOs;
using GymManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    /// <summary>
    /// Получить список клиентов с фильтрацией и пагинацией
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<ClientDto>>> GetClients(
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _clientService.GetClientsAsync(search, status, page, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Получить клиента по ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ClientDto>> GetClient(Guid id)
    {
        var client = await _clientService.GetClientByIdAsync(id);
        if (client == null)
            return NotFound(new { message = $"Клиент с ID {id} не найден" });
        return Ok(client);
    }

    /// <summary>
    /// Создать нового клиента
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ClientDto>> CreateClient([FromBody] CreateClientDto dto)
    {
        var client = await _clientService.CreateClientAsync(dto);
        return CreatedAtAction(nameof(GetClient), new { id = client.Id }, client);
    }

    /// <summary>
    /// Обновить клиента
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ClientDto>> UpdateClient(Guid id, [FromBody] UpdateClientDto dto)
    {
        try
        {
            var client = await _clientService.UpdateClientAsync(id, dto);
            return Ok(client);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Удалить клиента
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(Guid id)
    {
        try
        {
            await _clientService.DeleteClientAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
