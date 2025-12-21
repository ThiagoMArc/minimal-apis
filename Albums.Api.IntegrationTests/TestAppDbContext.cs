using Albums.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Albums.Api.IntegrationTests;

public class TestAppDbContext : AppDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseInMemoryDatabase("TestDb");
    }
}