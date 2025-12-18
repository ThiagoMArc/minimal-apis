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

    [Fact]
    public async Task GetAlbumById_ReturnsAlbum_WhenExists()
    {
        // Arrange
        var albumId = Guid.Parse("12345678-1234-1234-1234-123456789ABC");

        // Act
        var response = await _client.GetAsync($"v1/album/{albumId}");

        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result>();
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
    }

    [Fact]
    public async Task GetAlbumById_ReturnsNotFound_WhenNotExists()
    {
        // Arrange
        var albumId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"v1/album/{albumId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateAlbum_ReturnsCreated_WhenValid()
    {
        // Arrange
        var newAlbum = new AlbumViewModel
        {
            Title = "New Album",
            Artist = "New Artist",
            Year = 2024,
            TrackList = new List<string> { "Track 1", "Track 2" }
        };

        // Act
        var response = await _client.PostAsJsonAsync("v1/album", newAlbum);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<Result>();
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
    }

    [Fact]
    public async Task CreateAlbum_ReturnsBadRequest_WhenInvalid()
    {
        // Arrange
        var invalidAlbum = new AlbumViewModel(); // Empty, invalid

        // Act
        var response = await _client.PostAsJsonAsync("v1/album", invalidAlbum);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAlbum_ReturnsOk_WhenExists()
    {
        // Arrange
        var albumId = Guid.Parse("12345678-1234-1234-1234-123456789ABC");
        var updateModel = new AlbumUpdateViewModel
        {
            Title = "Updated Title",
            Artist = "Updated Artist",
            Year = 2025,
            TrackList = new List<string> { "Updated Track" }
        };

        // Act
        var response = await _client.PutAsJsonAsync($"v1/album/{albumId}", updateModel);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<Result>();
        Assert.True(result.Success);
    }

    [Fact]
    public async Task UpdateAlbum_ReturnsNotFound_WhenNotExists()
    {
        // Arrange
        var albumId = Guid.NewGuid();
        var updateModel = new AlbumUpdateViewModel { Title = "Test" };

        // Act
        var response = await _client.PutAsJsonAsync($"v1/album/{albumId}", updateModel);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAlbum_ReturnsOk_WhenExists()
    {
        // Arrange
        var albumId = Guid.Parse("12345678-1234-1234-1234-123456789ABC");

        // Act
        var response = await _client.DeleteAsync($"v1/album/{albumId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAlbum_ReturnsNotFound_WhenNotExists()
    {
        // Arrange
        var albumId = Guid.NewGuid();

        // Act
        var response = await _client.DeleteAsync($"v1/album/{albumId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task FilterAlbums_ReturnsFilteredResults()
    {
        // Arrange
        var filter = new AlbumFilterViewModel
        {
            Artist = "Test Artist"
        };

        // Act
        var response = await _client.PostAsJsonAsync("v1/album/info", filter);

        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result>();
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
    }
}