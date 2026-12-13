using GymManagement.API.Data;
using GymManagement.API.DTOs;
using GymManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.API.Services;

public interface IVisitService
{
    Task<PaginatedResponse<VisitDto>> GetVisitsAsync(Guid? membershipId, Guid? clientId, string? dateFrom, string? dateTo, int page, int pageSize);
    Task<VisitDto> CreateVisitAsync(CreateVisitDto dto);
    Task DeleteVisitAsync(Guid id);
}

public class VisitService : IVisitService
{
    private readonly AppDbContext _context;

    public VisitService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResponse<VisitDto>> GetVisitsAsync(Guid? membershipId, Guid? clientId, string? dateFrom, string? dateTo, int page, int pageSize)
    {
        var query = _context.Visits
            .Include(v => v.Membership)
                .ThenInclude(m => m.Client)
            .AsQueryable();

        if (membershipId.HasValue)
        {
            query = query.Where(v => v.MembershipId == membershipId.Value);
        }

        if (clientId.HasValue)
        {
            query = query.Where(v => v.Membership.ClientId == clientId.Value);
        }

        if (!string.IsNullOrWhiteSpace(dateFrom) && DateTime.TryParse(dateFrom, out var fromDate))
        {
            query = query.Where(v => v.DateTime >= fromDate);
        }

        if (!string.IsNullOrWhiteSpace(dateTo) && DateTime.TryParse(dateTo, out var toDate))
        {
            query = query.Where(v => v.DateTime <= toDate.AddDays(1));
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(v => v.DateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResponse<VisitDto>(
            items.Select(MapToDto).ToList(),
            totalCount,
            page,
            pageSize
        );
    }

    public async Task<VisitDto> CreateVisitAsync(CreateVisitDto dto)
    {
        var membership = await _context.Memberships
            .Include(m => m.Client)
            .FirstOrDefaultAsync(m => m.Id == dto.MembershipId)
            ?? throw new KeyNotFoundException($"Абонемент с ID {dto.MembershipId} не найден");

        // Business rule 1 & 2: Visit only with active membership
        if (membership.Status != MembershipStatus.Active)
            throw new InvalidOperationException("Посещение возможно только при активном абонементе");

        // Business rule 2: Expired membership cannot be used
        if (membership.EndDate < DateTime.UtcNow)
        {
            membership.Status = MembershipStatus.Expired;
            await _context.SaveChangesAsync();
            throw new InvalidOperationException("Абонемент просрочен. Посещение невозможно.");
        }

        // Business rule 3: Check visit limit
        if (membership.TotalVisits > 0 && membership.UsedVisits >= membership.TotalVisits)
        {
            membership.Status = MembershipStatus.Completed;
            await _context.SaveChangesAsync();
            throw new InvalidOperationException("Лимит посещений по абонементу исчерпан");
        }

        var visit = new Visit
        {
            Id = Guid.NewGuid(),
            DateTime = DateTime.UtcNow,
            Trainer = dto.Trainer,
            UserId = dto.UserId,
            MembershipId = dto.MembershipId
        };

        // Business rule 4: Decrement available visits
        if (membership.TotalVisits > 0)
        {
            membership.UsedVisits++;
            
            if (membership.UsedVisits >= membership.TotalVisits)
            {
                membership.Status = MembershipStatus.Completed;
            }
        }

        _context.Visits.Add(visit);
        await _context.SaveChangesAsync();

        await _context.Entry(visit).Reference(v => v.Membership).LoadAsync();
        await _context.Entry(membership).Reference(m => m.Client).LoadAsync();

        return MapToDto(visit);
    }

    public async Task DeleteVisitAsync(Guid id)
    {
        var visit = await _context.Visits
            .Include(v => v.Membership)
            .FirstOrDefaultAsync(v => v.Id == id)
            ?? throw new KeyNotFoundException($"Посещение с ID {id} не найдено");

        // Restore visit count
        var membership = visit.Membership;
        if (membership.TotalVisits > 0 && membership.UsedVisits > 0)
        {
            membership.UsedVisits--;
            if (membership.Status == MembershipStatus.Completed)
            {
                membership.Status = MembershipStatus.Active;
            }
        }

        _context.Visits.Remove(visit);
        await _context.SaveChangesAsync();
    }

    private static VisitDto MapToDto(Visit v) => new(
        v.Id,
        v.DateTime,
        v.Trainer,
        v.UserId,
        v.MembershipId,
        v.Membership != null ? new MembershipDto(
            v.Membership.Id,
            v.Membership.Type,
            v.Membership.StartDate,
            v.Membership.EndDate,
            v.Membership.TotalVisits,
            v.Membership.UsedVisits,
            v.Membership.Status,
            v.Membership.ClientId,
            v.Membership.Client != null ? new ClientDto(
                v.Membership.Client.Id,
                v.Membership.Client.FullName,
                v.Membership.Client.Phone,
                v.Membership.Client.Email,
                v.Membership.Client.RegistrationDate,
                v.Membership.Client.Status
            ) : null
        ) : null
    );
}
