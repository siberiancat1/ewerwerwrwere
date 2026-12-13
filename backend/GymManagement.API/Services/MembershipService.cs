using GymManagement.API.Data;
using GymManagement.API.DTOs;
using GymManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.API.Services;

public interface IMembershipService
{
    Task<PaginatedResponse<MembershipDto>> GetMembershipsAsync(Guid? clientId, string? status, int page, int pageSize);
    Task<MembershipDto?> GetMembershipByIdAsync(Guid id);
    Task<MembershipDto> CreateMembershipAsync(CreateMembershipDto dto);
    Task<MembershipDto> RenewMembershipAsync(RenewMembershipDto dto);
    Task<MembershipDto> FreezeMembershipAsync(Guid id);
    Task<MembershipDto> UnfreezeMembershipAsync(Guid id);
}

public class MembershipService : IMembershipService
{
    private readonly AppDbContext _context;

    public MembershipService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResponse<MembershipDto>> GetMembershipsAsync(Guid? clientId, string? status, int page, int pageSize)
    {
        var query = _context.Memberships.Include(m => m.Client).AsQueryable();

        if (clientId.HasValue)
        {
            query = query.Where(m => m.ClientId == clientId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<MembershipStatus>(status, out var statusEnum))
        {
            query = query.Where(m => m.Status == statusEnum);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(m => m.StartDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResponse<MembershipDto>(
            items.Select(MapToDto).ToList(),
            totalCount,
            page,
            pageSize
        );
    }

    public async Task<MembershipDto?> GetMembershipByIdAsync(Guid id)
    {
        var membership = await _context.Memberships
            .Include(m => m.Client)
            .FirstOrDefaultAsync(m => m.Id == id);
        return membership == null ? null : MapToDto(membership);
    }

    public async Task<MembershipDto> CreateMembershipAsync(CreateMembershipDto dto)
    {
        var client = await _context.Clients.FindAsync(dto.ClientId)
            ?? throw new KeyNotFoundException($"Клиент с ID {dto.ClientId} не найден");

        var endDate = CalculateEndDate(dto.Type, dto.StartDate);

        var membership = new Membership
        {
            Id = Guid.NewGuid(),
            Type = dto.Type,
            StartDate = dto.StartDate,
            EndDate = endDate,
            TotalVisits = dto.TotalVisits,
            UsedVisits = 0,
            Status = MembershipStatus.Active,
            ClientId = dto.ClientId
        };

        _context.Memberships.Add(membership);
        await _context.SaveChangesAsync();

        await _context.Entry(membership).Reference(m => m.Client).LoadAsync();

        return MapToDto(membership);
    }

    public async Task<MembershipDto> RenewMembershipAsync(RenewMembershipDto dto)
    {
        var membership = await _context.Memberships
            .Include(m => m.Client)
            .FirstOrDefaultAsync(m => m.Id == dto.MembershipId)
            ?? throw new KeyNotFoundException($"Абонемент с ID {dto.MembershipId} не найден");

        membership.EndDate = dto.NewEndDate;
        membership.TotalVisits += dto.AdditionalVisits;
        
        if (membership.Status == MembershipStatus.Expired || membership.Status == MembershipStatus.Completed)
        {
            membership.Status = MembershipStatus.Active;
        }

        await _context.SaveChangesAsync();

        return MapToDto(membership);
    }

    public async Task<MembershipDto> FreezeMembershipAsync(Guid id)
    {
        var membership = await _context.Memberships
            .Include(m => m.Client)
            .FirstOrDefaultAsync(m => m.Id == id)
            ?? throw new KeyNotFoundException($"Абонемент с ID {id} не найден");

        if (membership.Status != MembershipStatus.Active)
            throw new InvalidOperationException("Заморозить можно только активный абонемент");

        membership.Status = MembershipStatus.Frozen;
        await _context.SaveChangesAsync();

        return MapToDto(membership);
    }

    public async Task<MembershipDto> UnfreezeMembershipAsync(Guid id)
    {
        var membership = await _context.Memberships
            .Include(m => m.Client)
            .FirstOrDefaultAsync(m => m.Id == id)
            ?? throw new KeyNotFoundException($"Абонемент с ID {id} не найден");

        if (membership.Status != MembershipStatus.Frozen)
            throw new InvalidOperationException("Разморозить можно только замороженный абонемент");

        membership.Status = MembershipStatus.Active;
        await _context.SaveChangesAsync();

        return MapToDto(membership);
    }

    private static DateTime CalculateEndDate(MembershipType type, DateTime startDate)
    {
        return type switch
        {
            MembershipType.Monthly => startDate.AddMonths(1),
            MembershipType.Quarterly => startDate.AddMonths(3),
            MembershipType.HalfYearly => startDate.AddMonths(6),
            MembershipType.Yearly => startDate.AddYears(1),
            MembershipType.Single => startDate.AddDays(1),
            _ => startDate.AddMonths(1)
        };
    }

    private static MembershipDto MapToDto(Membership m) => new(
        m.Id,
        m.Type,
        m.StartDate,
        m.EndDate,
        m.TotalVisits,
        m.UsedVisits,
        m.Status,
        m.ClientId,
        m.Client != null ? new ClientDto(
            m.Client.Id,
            m.Client.FullName,
            m.Client.Phone,
            m.Client.Email,
            m.Client.RegistrationDate,
            m.Client.Status
        ) : null
    );
}
