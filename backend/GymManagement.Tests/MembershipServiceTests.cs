using GymManagement.API.Data;
using GymManagement.API.DTOs;
using GymManagement.API.Models;
using GymManagement.API.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;

namespace GymManagement.Tests;

public class MembershipServiceTests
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
    public async Task CreateMembership_ShouldCalculateEndDate()
    {
        // Arrange
        using var context = CreateDbContext();
        var clientId = Guid.NewGuid();
        
        context.Clients.Add(new Client
        {
            Id = clientId,
            FullName = "Test Client",
            Phone = "+79991234567",
            Email = "test@test.com",
            RegistrationDate = DateTime.UtcNow,
            Status = ClientStatus.Active
        });
        await context.SaveChangesAsync();

        var service = new MembershipService(context);
        var startDate = new DateTime(2024, 6, 1);
        var dto = new CreateMembershipDto(MembershipType.Monthly, startDate, 20, clientId);

        // Act
        var result = await service.CreateMembershipAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.StartDate.Should().Be(startDate);
        result.EndDate.Should().Be(startDate.AddMonths(1));
        result.Status.Should().Be(MembershipStatus.Active);
        result.TotalVisits.Should().Be(20);
        result.UsedVisits.Should().Be(0);
    }

    [Fact]
    public async Task CreateMembership_Yearly_ShouldSetCorrectEndDate()
    {
        // Arrange
        using var context = CreateDbContext();
        var clientId = Guid.NewGuid();
        
        context.Clients.Add(new Client
        {
            Id = clientId,
            FullName = "Test Client",
            Phone = "+79991234567",
            Email = "test@test.com",
            RegistrationDate = DateTime.UtcNow,
            Status = ClientStatus.Active
        });
        await context.SaveChangesAsync();

        var service = new MembershipService(context);
        var startDate = new DateTime(2024, 6, 1);
        var dto = new CreateMembershipDto(MembershipType.Yearly, startDate, 0, clientId);

        // Act
        var result = await service.CreateMembershipAsync(dto);

        // Assert
        result.EndDate.Should().Be(startDate.AddYears(1));
    }

    [Fact]
    public async Task FreezeMembership_ActiveMembership_ShouldFreeze()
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

        var service = new MembershipService(context);

        // Act
        var result = await service.FreezeMembershipAsync(membershipId);

        // Assert
        result.Status.Should().Be(MembershipStatus.Frozen);
    }

    [Fact]
    public async Task FreezeMembership_ExpiredMembership_ShouldThrow()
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
            Status = MembershipStatus.Expired,
            ClientId = clientId
        });
        await context.SaveChangesAsync();

        var service = new MembershipService(context);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.FreezeMembershipAsync(membershipId));
    }

    [Fact]
    public async Task RenewMembership_ShouldExtendEndDate()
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
            UsedVisits = 15,
            Status = MembershipStatus.Expired,
            ClientId = clientId
        });
        await context.SaveChangesAsync();

        var service = new MembershipService(context);
        var newEndDate = DateTime.UtcNow.AddDays(30);
        var dto = new RenewMembershipDto(membershipId, newEndDate, 10);

        // Act
        var result = await service.RenewMembershipAsync(dto);

        // Assert
        result.EndDate.Should().Be(newEndDate);
        result.TotalVisits.Should().Be(30); // 20 + 10
        result.Status.Should().Be(MembershipStatus.Active);
    }
}
