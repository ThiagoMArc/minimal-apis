using Albums.Api.Configuration;
using Albums.Api.Data;
using Albums.Api.Models;
using Albums.Api.Utils;
using Albums.Api.ViewModels;

var builder = WebApplication.CreateBuilder(args);

builder.ResolveDependencies();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapGet("v1/albums/{pageSize}/{pageIndex}", (IAlbumRepository repo, int pageSize, int pageIndex) =>
{
    if (pageSize <= 0 || pageIndex <= 0)
        return Results.BadRequest(new Result(false, "Page index and page size must be greater than 0", new { }));

    IQueryable<Album> albums = repo.GetAll();
    PagedList<Album> albumsPaged = PagedList<Album>.ToPagedList(albums, pageIndex, pageSize);

    Result result = new(true,
                        "Data successfully retrieved",
                        new
                        {
                            currentPage = albumsPaged.CurrentPage,
                            totalPages = albumsPaged.TotalPages,
                            pageSize = albumsPaged.PageSize,
                            totalCount = albumsPaged.TotalCount,
                            result = albumsPaged
                        });

    return Results.Ok(result);
})
.WithName("GetAlbums")
.WithOpenApi(operation => new(operation)
{
    Description = "Get All Albums"
})
.Produces<List<Album>>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest);

app.MapGet("v1/album/{id}", async (AppDbContext dbContext, Guid id) =>
{
    return await dbContext.Albums.FindAsync(id) is Album album ?
        Results.Ok(new Result(true, "Data successfully retrieved", album)) : Results.NotFound();
})
.WithName("GetAlbumById")
.WithOpenApi(operation => new(operation)
{
    Description = "Get An Album By Id"
})
.Produces<Album>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.MapPost("v1/album/info", async (IAlbumRepository repo, AlbumFilterViewModel albumFilter) =>
{
    Func<Album, bool>? predicate = null;

    if (albumFilter != null)
    {
        if (!string.IsNullOrWhiteSpace(albumFilter.Artist))
            predicate = a => string.Equals(a.Artist, albumFilter.Artist, StringComparison.InvariantCultureIgnoreCase);

        if (!string.IsNullOrWhiteSpace(albumFilter.Title))
            predicate += a => string.Equals(a.Title, albumFilter.Title, StringComparison.InvariantCultureIgnoreCase);

        if (albumFilter.Year != null)
            predicate += a => a.Year == albumFilter.Year.Value;
    }

    IEnumerable<Album>? result = predicate != null ? repo.Where(predicate) :
                                     repo.GetAll().AsEnumerable();

    return Results.Ok(new Result(true, "Data successfully retrieved", result));
})
.WithName("FilterAlbum")
.WithOpenApi(operation => new(operation)
{
    Description = "Filter Albums by their infos"
})
.Produces<Album>(StatusCodes.Status200OK);

app.MapPost("v1/album", async (IAlbumRepository repo, AlbumViewModel albumViewModel) =>
{
    albumViewModel.Validate();

    if (!albumViewModel.IsValid)
        return Results.BadRequest(new Result(false, "Invalid request", albumViewModel.Notifications));

    if (repo.Where(a => string.Equals(a.Title, albumViewModel.Title, StringComparison.InvariantCultureIgnoreCase)
                     && string.Equals(a.Artist, albumViewModel.Artist, StringComparison.InvariantCultureIgnoreCase)).Any())
        return Results.BadRequest(new Result(false, "Album already exists", new { }));

    Album album = albumViewModel.ToEntity();

    repo.Add(album);
    await repo.SaveChangesAsync();

    return Results.Created($"v1/album/{album.Id}", new Result(true, "Successfully created", album));
})
.WithName("CreateAlbum")
.WithOpenApi(operation => new(operation)
{
    Description = "Register an Album"
})
.Produces<Album>(StatusCodes.Status201Created)
.Produces(StatusCodes.Status400BadRequest);

app.MapPut("v1/album/{id}",
  async (IAlbumRepository repo, AlbumUpdateViewModel albumViewModel, Guid id) =>
  {
      Album? album = await repo.GetByIdAsync(id);

      if (album is null)
          return Results.NotFound();

      if (!string.IsNullOrWhiteSpace(albumViewModel.Title))
          album.Title = albumViewModel.Title;

      if (!string.IsNullOrWhiteSpace(albumViewModel.Artist))
          album.Artist = albumViewModel?.Artist;

      if (albumViewModel?.Year is not null and not 0)
          album.Year = albumViewModel.Year.Value;

      if (albumViewModel?.TrackList is not null && albumViewModel.TrackList.Count != 0)
          album.Tracklist = albumViewModel.TrackList;

      repo.Update(album);

      await repo.SaveChangesAsync();

      return Results.Ok(new Result(true, "Successfully updated", album));
  })
.WithName("UpdateAlbum")
.WithOpenApi(operation => new(operation)
{
    Description = "Updates an Album"
})
.Produces<Album>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.MapDelete("v1/album/{id}", async (IAlbumRepository repo, Guid id) =>
{
    Album? album = await repo.GetByIdAsync(id);

    if (album is null)
        return Results.NotFound();

    repo.Delete(album);
    await repo.SaveChangesAsync();

    return Results.NoContent();
})
.WithName("DeleteAlbum")
.WithOpenApi(operation => new(operation)
{
    Description = "Deletes an Album"
})
.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound);

app.Run();

public partial class Program { }
