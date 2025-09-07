using Microsoft.AspNetCore.Mvc;
using MovieApiProject.Models;
using MovieApiProject.Dtos;
using MovieApiProject.Data;
using SQLitePCL;
using Microsoft.EntityFrameworkCore;

namespace MovieApiProject.Controllers;

[ApiController]
[Route("[controller]")]

public class ReviewController : ControllerBase
{
    private readonly AppDbContext _context;
    public ReviewController(AppDbContext context)
    {
        _context = context;
    }
    [HttpPost("post")]
    public IActionResult AddReview(int movieId, [FromBody] ReviewCreateDto createDto)
    {
        var movie = _context.Movies.Find(movieId);
        if (movie == null) return NotFound($"Movie with ID {movieId} not found.");

        var review = new Review
        {
            MovieId = movieId,
            UserId = createDto.UserId,
            ReviewerName = createDto.ReviewerName,
            Comment = createDto.Comment,
            Rating = createDto.Rating
        };

        _context.Reviews.Add(review);
        _context.SaveChanges();

        return Ok(review);
    }
    [HttpGet("get-review")]
    public IActionResult GetReviews(int movieId)
    {
        var reviews = _context.Reviews
        .Where(review => review.MovieId == movieId)
        .Select(review => new ReviewReadDto
        {
            Id = review.Id,
            UserId = review.UserId,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating,
        })
        .ToList();
        return Ok(reviews);
    }

    [HttpPut("update-review")]
    public IActionResult UpdateMovie(int movieId, [FromBody] ReviewUpdateDto updateDto)
    {
        var review = _context.Reviews.FirstOrDefault(review => review.Id == movieId);
        if (review == null) return NotFound();
        review.UserId = updateDto.UserId;
        review.ReviewerName = updateDto.ReviewerName;
        review.Comment = updateDto.Comment;
        review.Rating = updateDto.Rating;

        _context.SaveChanges();
        return NoContent();

    }

    [HttpDelete("by-Id")]
    public IActionResult DeleteReview(int movieId)
    {
        var review = _context.Reviews.FirstOrDefault(review => review.Id == movieId);
        if (review == null)
            return NotFound($"Review not found");

        _context.Reviews.Remove(review);
        _context.SaveChanges();
        
        return NoContent();
    }
}