using GymManagement.API.Data;
using GymManagement.API.DTOs;
using GymManagement.API.Models;
using GymManagement.API.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;

namespace GymManagement.Tests;

public class ClientServiceTests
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
    public async Task CreateClient_ShouldSucceed()
    {
        // Arrange
        using var context = CreateDbContext();
        var service = new ClientService(context);
        var dto = new CreateClientDto(
            "Иванов Иван Иванович",
            "+79991234567",
            "ivanov@test.com",
            ClientStatus.Active
        );

        // Act
        var result = await service.CreateClientAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.FullName.Should().Be("Иванов Иван Иванович");
        result.Phone.Should().Be("+79991234567");
        result.Email.Should().Be("ivanov@test.com");
        result.Status.Should().Be(ClientStatus.Active);
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetClients_WithSearchFilter_ShouldReturnFilteredResults()
    {
        // Arrange
        using var context = CreateDbContext();
        
        context.Clients.AddRange(
            new Client { Id = Guid.NewGuid(), FullName = "Иванов Иван", Phone = "+79991111111", Email = "i@test.com", RegistrationDate = DateTime.UtcNow, Status = ClientStatus.Active },
            new Client { Id = Guid.NewGuid(), FullName = "Петров Пётр", Phone = "+79992222222", Email = "p@test.com", RegistrationDate = DateTime.UtcNow, Status = ClientStatus.Active },
            new Client { Id = Guid.NewGuid(), FullName = "Сидоров Сидор", Phone = "+79993333333", Email = "s@test.com", RegistrationDate = DateTime.UtcNow, Status = ClientStatus.Inactive }
        );
        await context.SaveChangesAsync();

        var service = new ClientService(context);

        // Act
        var result = await service.GetClientsAsync("Иванов", null, 1, 10);

        // Assert
        result.TotalCount.Should().Be(1);
        result.Items.Should().HaveCount(1);
        result.Items[0].FullName.Should().Be("Иванов Иван");
    }

    [Fact]
    public async Task GetClients_WithStatusFilter_ShouldReturnFilteredResults()
    {
        // Arrange
        using var context = CreateDbContext();
        
        context.Clients.AddRange(
            new Client { Id = Guid.NewGuid(), FullName = "Иванов Иван", Phone = "+79991111111", Email = "i@test.com", RegistrationDate = DateTime.UtcNow, Status = ClientStatus.Active },
            new Client { Id = Guid.NewGuid(), FullName = "Петров Пётр", Phone = "+79992222222", Email = "p@test.com", RegistrationDate = DateTime.UtcNow, Status = ClientStatus.Active },
            new Client { Id = Guid.NewGuid(), FullName = "Сидоров Сидор", Phone = "+79993333333", Email = "s@test.com", RegistrationDate = DateTime.UtcNow, Status = ClientStatus.Inactive }
        );
        await context.SaveChangesAsync();

        var service = new ClientService(context);

        // Act
        var result = await service.GetClientsAsync(null, "Active", 1, 10);

        // Assert
        result.TotalCount.Should().Be(2);
        result.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task UpdateClient_ShouldModifyFields()
    {
        // Arrange
        using var context = CreateDbContext();
        var clientId = Guid.NewGuid();
        
        context.Clients.Add(new Client
        {
            Id = clientId,
            FullName = "Иванов Иван",
            Phone = "+79991111111",
            Email = "i@test.com",
            RegistrationDate = DateTime.UtcNow,
            Status = ClientStatus.Active
        });
        await context.SaveChangesAsync();

        var service = new ClientService(context);
        var dto = new UpdateClientDto(
            "Иванов Иван Иванович",
            "+79999999999",
            "new@test.com",
            ClientStatus.Blocked
        );

        // Act
        var result = await service.UpdateClientAsync(clientId, dto);

        // Assert
        result.FullName.Should().Be("Иванов Иван Иванович");
        result.Phone.Should().Be("+79999999999");
        result.Email.Should().Be("new@test.com");
        result.Status.Should().Be(ClientStatus.Blocked);
    }

    [Fact]
    public async Task DeleteClient_ShouldRemoveClient()
    {
        // Arrange
        using var context = CreateDbContext();
        var clientId = Guid.NewGuid();
        
        context.Clients.Add(new Client
        {
            Id = clientId,
            FullName = "Иванов Иван",
            Phone = "+79991111111",
            Email = "i@test.com",
            RegistrationDate = DateTime.UtcNow,
            Status = ClientStatus.Active
        });
        await context.SaveChangesAsync();

        var service = new ClientService(context);

        // Act
        await service.DeleteClientAsync(clientId);

        // Assert
        var client = await context.Clients.FindAsync(clientId);
        client.Should().BeNull();
    }
}
