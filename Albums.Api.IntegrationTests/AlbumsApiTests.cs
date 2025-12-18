using System.Net;
using System.Net.Http.Json;
using Xunit;
using Albums.Api.ViewModels;
using Albums.Api.Models;

namespace Albums.Api.IntegrationTests;

public class AlbumsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AlbumsApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAlbums_ReturnsSuccessAndPagedList()
    {
        // Arrange
        var pageSize = 10;
        var pageIndex = 1;

        // Act
        var response = await _client.GetAsync($"v1/albums/{pageSize}/{pageIndex}");

        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result>();
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
    }
}