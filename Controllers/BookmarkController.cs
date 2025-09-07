using Microsoft.AspNetCore.Mvc;
using MovieApiProject.Models;
using MovieApiProject.Data;
using MovieApiProject.Dtos;
using Microsoft.EntityFrameworkCore;

namespace MovieApiProject.Controllers;

[ApiController]
[Route("[controller]")]

public class BookmarkController : ControllerBase
{
    private readonly AppDbContext _context;
    public BookmarkController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("add")]
    public IActionResult AddBookmark([FromBody] BookmarkCreateDto createDto)
    {
        var bookmark = new Bookmark
        {
            UserId = createDto.UserId,
            MovieId = createDto.MovieId,
        };
        _context.Bookmarks.Add(bookmark);
        _context.SaveChanges();
        var bookmarkReadDto = new BookmarkReadDto
        {
            Id = bookmark.Id,
            UserId = bookmark.UserId,
            MovieId = bookmark.MovieId
        };
        return Ok(bookmark);
    }
    [HttpGet("user/{userId}")]
    public IActionResult GetBookmarksByUser(int userId)
    {
        var bookmarks = _context.Bookmarks
            .Where(b => b.UserId == userId)
            .Select(b => new BookmarkReadDto
            {
                Id = b.Id,
                UserId = b.UserId,
                MovieId = b.MovieId
            })
            .ToList();

        if (!bookmarks.Any())
            return NotFound($"No bookmarks found for user with ID {userId}.");

        return Ok(bookmarks);
    }

    [HttpDelete("{userId}/{movieId}")]
    public IActionResult DeleteBookmark(int userId, int movieId)
    {
        var bookmark = _context.Bookmarks
            .FirstOrDefault(b => b.UserId == userId && b.MovieId == movieId);

        if (bookmark == null)
            return NotFound($"Bookmark not found for User {userId} and Movie {movieId}.");

        _context.Bookmarks.Remove(bookmark);
        _context.SaveChanges();

        return NoContent();
    }

}
