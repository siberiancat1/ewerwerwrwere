using GymManagement.API.Models;

namespace GymManagement.API.DTOs;

// Client DTOs
public record ClientDto(
    Guid Id,
    string FullName,
    string Phone,
    string Email,
    DateTime RegistrationDate,
    ClientStatus Status
);

public record CreateClientDto(
    string FullName,
    string Phone,
    string Email,
    ClientStatus Status
);

public record UpdateClientDto(
    string FullName,
    string Phone,
    string Email,
    ClientStatus Status
);

// Membership DTOs
public record MembershipDto(
    Guid Id,
    MembershipType Type,
    DateTime StartDate,
    DateTime EndDate,
    int TotalVisits,
    int UsedVisits,
    MembershipStatus Status,
    Guid ClientId,
    ClientDto? Client
);

public record CreateMembershipDto(
    MembershipType Type,
    DateTime StartDate,
    int TotalVisits,
    Guid ClientId
);

public record RenewMembershipDto(
    Guid MembershipId,
    DateTime NewEndDate,
    int AdditionalVisits
);

// Visit DTOs
public record VisitDto(
    Guid Id,
    DateTime DateTime,
    string? Trainer,
    string UserId,
    Guid MembershipId,
    MembershipDto? Membership
);

public record CreateVisitDto(
    Guid MembershipId,
    string? Trainer,
    string UserId
);

// Pagination
public record PaginatedResponse<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);
