using System.Net.Http.Json;
using Xunit;
using Albums.Api.Models;
using Albums.Api.ViewModels;
using Newtonsoft.Json;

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
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<Result>();
        Assert.NotNull(result?.Data);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(10, 0)]
    [InlineData(0, 0)]
    [InlineData(-1, -1)]
    public async Task GetAlbums_ReturnsBadRequest_WhenInvalidPageParametersAreProvided(int pageSize, int pageIndex)
    {
        // Arrange & Act
        var response = await _client.GetAsync($"v1/albums/{pageSize}/{pageIndex}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAlbumById_ReturnsSuccessAndAlbum()
    {
        // Arrange
        var albumId = "12345678-1234-1234-1234-123456789ABC";
        // Act
        var response = await _client.GetAsync($"v1/album/{albumId}");
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<Result>();
        Assert.NotNull(result?.Data);
    }

    [Fact]
    public async Task GetAlbumById_ReturnsNotFound_WhenInexistentIdIsProvided()
    {
        // Arrange
        var albumId = "12345678-1234-1234-1234-123456789ABD";
        // Act
        var response = await _client.GetAsync($"v1/album/{albumId}");
        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RegisterAlbum_ReturnsCreated()
    {
        //Arrange
        var album = new AlbumViewModel
        {
            Title = "Teste 2",
            Artist = "Teste Artist 2",
            Year = 2024,
            TrackList = ["Track 1", "Track 2", "Track 3"]
        };

        //Act
        var responsePost = await _client.PostAsJsonAsync("v1/album", album);
        var createdAlbumResult = await responsePost.Content.ReadFromJsonAsync<Result>();
        var createdAlbum = JsonConvert.DeserializeObject<Album>(createdAlbumResult?.Data.ToString() ?? "");

        //Assert
        Assert.Equal(System.Net.HttpStatusCode.Created, responsePost.StatusCode);
        Assert.NotNull(createdAlbum?.Id);
    }

    [Theory]
    [MemberData(nameof(GetAlbumInvalidData))]
    public async Task RegisterAlbum_ReturnsBadRequest_WhenInvalidAlbumDataIsProvided(AlbumViewModel album)
    {
        // Arrange & Act
        var responsePost = await _client.PostAsJsonAsync("v1/album", album);

        //Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, responsePost.StatusCode);
    }

    public static IEnumerable<object[]?> GetAlbumInvalidData()
    {
        var albumData = new List<object[]>
            {
                new object[]
                {
                    new AlbumViewModel
                    {
                        Title = "",
                        Artist = "An Artist",
                        Year = 2022,
                        TrackList = ["Track 1", "Track 2"]
                    }
                },
                new object[]
                {
                    new AlbumViewModel
                    {
                        Title = "An Album",
                        Artist = "",
                        Year = 2022,
                        TrackList = ["Track 1", "Track 2"]
                    }
                },
                new object[]
                {
                    new AlbumViewModel
                    {
                        Title = "An Album",
                        Artist = "An Artist",
                        Year = -2002,
                        TrackList = ["Track 1", "Track 2"]
                    }
                },
                new object[]
                {
                    new AlbumViewModel
                    {
                        Title = "An Album",
                        Artist = "An Artist",
                        Year = 2022,
                        TrackList = []
                    }
                }
            };

        return albumData;
    }

    [Fact]
    public async Task UpdateAlbum_ReturnsOk()
    {
        //Arrange
        var albumUpdate = new AlbumUpdateViewModel
        {
            Title = "Updated Test Album",
            Artist = "Updated Test Artist",
            Year = 2025,
            TrackList = ["Updated Track 1", "Updated Track 2"]
        };

        var albumId = "12345678-1234-1234-1234-123456789ABC";

        //Act
        var responsePut = await _client.PutAsJsonAsync($"v1/album/{albumId}", albumUpdate);
        var resultPut = await responsePut.Content.ReadFromJsonAsync<Result>();
        var updatedAlbum = JsonConvert.DeserializeObject<Album>(resultPut?.Data.ToString() ?? "");

        //Assert
        Assert.Equal(System.Net.HttpStatusCode.OK, responsePut.StatusCode);
        Assert.Equal("Updated Test Album", updatedAlbum?.Title);
        Assert.Equal("Updated Test Artist", updatedAlbum?.Artist);
        Assert.Equal(2025, updatedAlbum?.Year);
        Assert.Equal(2, updatedAlbum?.Tracklist?.Count());
    }

    [Fact]
    public async Task UpdateAlbum_ReturnsNotFound_WhenInexistentIdIsProvided()
    {
        //Arrange
        var albumUpdate = new AlbumUpdateViewModel
        {
            Title = "Updated Test Album",
            Artist = "Updated Test Artist",
            Year = 2025,
            TrackList = ["Updated Track 1", "Updated Track 2"]
        };

        var albumId = "12345678-1234-1234-1234-123456789ABD";

        //Act
        var responsePut = await _client.PutAsJsonAsync($"v1/album/{albumId}", albumUpdate);

        //Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, responsePut.StatusCode);
    }

    [Fact]
    public async Task DeleteAlbum_ReturnsNoContent()
    {
        // Arrange
        var album = new AlbumViewModel
        {
            Title = "Album to Delete",
            Artist = "Test Artist",
            Year = 2024,
            TrackList = ["Track 1", "Track 2"]
        };

        var createResponse = await _client.PostAsJsonAsync("v1/album", album);
        var createdAlbumResult = await createResponse.Content.ReadFromJsonAsync<Result>();
        var createdAlbum = JsonConvert.DeserializeObject<Album>(createdAlbumResult?.Data.ToString() ?? "");

        // Act
        var deleteResponse = await _client.DeleteAsync($"v1/album/{createdAlbum?.Id}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NoContent, deleteResponse.StatusCode);
        var getResponse = await _client.GetAsync($"v1/album/{createdAlbum?.Id}");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteAlbum_ReturnsNotFound_WhenInexistentIdIsProvided()
    {
        // Arrange
        var albumId = "12345678-1234-1234-1234-123456789ABD";

        // Act
        var deleteResponse = await _client.DeleteAsync($"v1/album/{albumId}");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.NotFound, deleteResponse.StatusCode);
    }
}