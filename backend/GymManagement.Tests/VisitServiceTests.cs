using GymManagement.API.Data;
using GymManagement.API.DTOs;
using GymManagement.API.Models;
using GymManagement.API.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;

namespace GymManagement.Tests;

public class VisitServiceTests
{
    private AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task CreateVisit_WithActiveMembership_ShouldSucceed()
    {
        // Arrange
        using var context = CreateDbContext();
        var clientId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();

        context.Clients.Add(new Client
        {
            Id = clientId,
            FullName = "Test Client",
            Phone = "+79991234567",
            Email = "test@test.com",
            RegistrationDate = DateTime.UtcNow,
            Status = ClientStatus.Active
        });

        context.Memberships.Add(new Membership
        {
            Id = membershipId,
            Type = MembershipType.Monthly,
            StartDate = DateTime.UtcNow.AddDays(-5),
            EndDate = DateTime.UtcNow.AddDays(25),
            TotalVisits = 20,
            UsedVisits = 5,
            Status = MembershipStatus.Active,
            ClientId = clientId
        });

        await context.SaveChangesAsync();

        var service = new VisitService(context);
        var dto = new CreateVisitDto(membershipId, null, "system");

        // Act
        var result = await service.CreateVisitAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.MembershipId.Should().Be(membershipId);
        
        var membership = await context.Memberships.FindAsync(membershipId);
        membership!.UsedVisits.Should().Be(6);
    }

    [Fact]
    public async Task CreateVisit_WithExpiredMembership_ShouldThrow()
    {
        // Arrange
        using var context = CreateDbContext();
        var clientId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();

        context.Clients.Add(new Client
        {
            Id = clientId,
            FullName = "Test Client",
            Phone = "+79991234567",
            Email = "test@test.com",
            RegistrationDate = DateTime.UtcNow,
            Status = ClientStatus.Active
        });

        context.Memberships.Add(new Membership
        {
            Id = membershipId,
            Type = MembershipType.Monthly,
            StartDate = DateTime.UtcNow.AddDays(-35),
            EndDate = DateTime.UtcNow.AddDays(-5),
            TotalVisits = 20,
            UsedVisits = 5,
            Status = MembershipStatus.Active,
            ClientId = clientId
        });

        await context.SaveChangesAsync();

        var service = new VisitService(context);
        var dto = new CreateVisitDto(membershipId, null, "system");

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateVisitAsync(dto));
    }

    [Fact]
    public async Task CreateVisit_WithExhaustedVisits_ShouldThrow()
    {
        // Arrange
        using var context = CreateDbContext();
        var clientId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();

        context.Clients.Add(new Client
        {
            Id = clientId,
            FullName = "Test Client",
            Phone = "+79991234567",
            Email = "test@test.com",
            RegistrationDate = DateTime.UtcNow,
            Status = ClientStatus.Active
        });

        context.Memberships.Add(new Membership
        {
            Id = membershipId,
            Type = MembershipType.Single,
            StartDate = DateTime.UtcNow.AddDays(-1),
            EndDate = DateTime.UtcNow.AddDays(30),
            TotalVisits = 1,
            UsedVisits = 1,
            Status = MembershipStatus.Active,
            ClientId = clientId
        });

        await context.SaveChangesAsync();

        var service = new VisitService(context);
        var dto = new CreateVisitDto(membershipId, null, "system");

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateVisitAsync(dto));
    }

    [Fact]
    public async Task CreateVisit_WithFrozenMembership_ShouldThrow()
    {
        // Arrange
        using var context = CreateDbContext();
        var clientId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();

        context.Clients.Add(new Client
        {
            Id = clientId,
            FullName = "Test Client",
            Phone = "+79991234567",
            Email = "test@test.com",
            RegistrationDate = DateTime.UtcNow,
            Status = ClientStatus.Active
        });

        context.Memberships.Add(new Membership
        {
            Id = membershipId,
            Type = MembershipType.Monthly,
            StartDate = DateTime.UtcNow.AddDays(-5),
            EndDate = DateTime.UtcNow.AddDays(25),
            TotalVisits = 20,
            UsedVisits = 5,
            Status = MembershipStatus.Frozen,
            ClientId = clientId
        });

        await context.SaveChangesAsync();

        var service = new VisitService(context);
        var dto = new CreateVisitDto(membershipId, null, "system");

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateVisitAsync(dto));
    }

    [Fact]
    public async Task DeleteVisit_ShouldRestoreVisitCount()
    {
        // Arrange
        using var context = CreateDbContext();
        var clientId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        var visitId = Guid.NewGuid();

        context.Clients.Add(new Client
        {
            Id = clientId,
            FullName = "Test Client",
            Phone = "+79991234567",
            Email = "test@test.com",
            RegistrationDate = DateTime.UtcNow,
            Status = ClientStatus.Active
        });

        context.Memberships.Add(new Membership
        {
            Id = membershipId,
            Type = MembershipType.Monthly,
            StartDate = DateTime.UtcNow.AddDays(-5),
            EndDate = DateTime.UtcNow.AddDays(25),
            TotalVisits = 20,
            UsedVisits = 5,
            Status = MembershipStatus.Active,
            ClientId = clientId
        });

        context.Visits.Add(new Visit
        {
            Id = visitId,
            DateTime = DateTime.UtcNow,
            UserId = "system",
            MembershipId = membershipId
        });

        await context.SaveChangesAsync();

        var service = new VisitService(context);

        // Act
        await service.DeleteVisitAsync(visitId);

        // Assert
        var membership = await context.Memberships.FindAsync(membershipId);
        membership!.UsedVisits.Should().Be(4);
    }
}
