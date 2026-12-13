using GymManagement.API.Data;
using GymManagement.API.DTOs;
using GymManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.API.Services;

public interface IClientService
{
    Task<PaginatedResponse<ClientDto>> GetClientsAsync(string? search, string? status, int page, int pageSize);
    Task<ClientDto?> GetClientByIdAsync(Guid id);
    Task<ClientDto> CreateClientAsync(CreateClientDto dto);
    Task<ClientDto> UpdateClientAsync(Guid id, UpdateClientDto dto);
    Task DeleteClientAsync(Guid id);
}

public class ClientService : IClientService
{
    private readonly AppDbContext _context;

    public ClientService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResponse<ClientDto>> GetClientsAsync(string? search, string? status, int page, int pageSize)
    {
        var query = _context.Clients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => 
                c.FullName.Contains(search) || c.Phone.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ClientStatus>(status, out var statusEnum))
        {
            query = query.Where(c => c.Status == statusEnum);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(c => c.RegistrationDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResponse<ClientDto>(
            items.Select(MapToDto).ToList(),
            totalCount,
            page,
            pageSize
        );
    }

    public async Task<ClientDto?> GetClientByIdAsync(Guid id)
    {
        var client = await _context.Clients.FindAsync(id);
        return client == null ? null : MapToDto(client);
    }

    public async Task<ClientDto> CreateClientAsync(CreateClientDto dto)
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Phone = dto.Phone,
            Email = dto.Email,
            RegistrationDate = DateTime.UtcNow,
            Status = dto.Status
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return MapToDto(client);
    }

    public async Task<ClientDto> UpdateClientAsync(Guid id, UpdateClientDto dto)
    {
        var client = await _context.Clients.FindAsync(id)
            ?? throw new KeyNotFoundException($"Клиент с ID {id} не найден");

        client.FullName = dto.FullName;
        client.Phone = dto.Phone;
        client.Email = dto.Email;
        client.Status = dto.Status;

        await _context.SaveChangesAsync();

        return MapToDto(client);
    }

    public async Task DeleteClientAsync(Guid id)
    {
        var client = await _context.Clients.FindAsync(id)
            ?? throw new KeyNotFoundException($"Клиент с ID {id} не найден");

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
    }

    private static ClientDto MapToDto(Client client) => new(
        client.Id,
        client.FullName,
        client.Phone,
        client.Email,
        client.RegistrationDate,
        client.Status
    );
}
