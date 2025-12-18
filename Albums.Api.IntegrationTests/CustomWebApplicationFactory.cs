using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Albums.Api.Data;
using Albums.Api.Models;

namespace Albums.Api.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.AddDbContext<AppDbContext, TestAppDbContext>();

            var sp = services.BuildServiceProvider();

            using (var scope = sp.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();

                // Seed data if needed
                if (!db.Albums.Any())
                {
                    db.Albums.Add(new Album
                    {
                        Id = Guid.Parse("12345678-1234-1234-1234-123456789ABC"),
                        Title = "Test Album",
                        Artist = "Test Artist",
                        Year = 2023,
                        Tracklist = new List<string> { "Track 1", "Track 2" }
                    });
                    db.SaveChanges();
                }
            }
        });
    }
}