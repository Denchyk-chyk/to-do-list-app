using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Data.Contexts;

namespace WebApi.Tests.IntegrationTests;

public class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    private SqliteConnection? connection;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        this.connection = new SqliteConnection("Data Source=:memory:");
        this.connection.Open();

        _ = builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<TodoListDbContext>));

            if (descriptor != null)
            {
                _ = services.Remove(descriptor);
            }

            _ = services.AddDbContext<TodoListDbContext>(options =>
            {
                _ = options.UseSqlite(this.connection);
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            this.connection?.Close();
            this.connection?.Dispose();
        }
        base.Dispose(disposing);
    }
}
