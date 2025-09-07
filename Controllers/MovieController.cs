using Microsoft.AspNetCore.Mvc;
using MovieApiProject.Models;
using MovieApiProject.Dtos;
using MovieApiProject.Data;
using SQLitePCL;
using Microsoft.EntityFrameworkCore;

namespace MovieApiProject.Controllers;

[ApiController]
[Route("[controller]")]

public class MovieController : ControllerBase
{
    private readonly AppDbContext _context;
    public MovieController(AppDbContext context)
    {
        _context = context;
    }
    // get movie by name
    [HttpGet("by-name")]
    public IActionResult GetByName(string name)
    {
        // var movie = _context.Movies.FirstOrDefault(movie => movie.Title == name);
        var movie = _context.Movies
                        .Include(movie => movie.Reviews)   // 👈 load related reviews
                        .FirstOrDefault(movie => movie.Title == name);

        if (movie == null)
            return NotFound($"Movie with name '{name}' not found.");

        return Ok(movie);
    }

    // get all movie
    [HttpGet("get-movies")]
    public IActionResult GetMovies()
    {
        var allMovie = _context.Movies.Select(movie => new MovieReadDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Genre = movie.Genre,
            Rating = movie.Rating,
            ReleaseDate = movie.ReleaseDate
        })
        .ToList();

        return Ok(allMovie);
    }

    //get movie by Id  
    [HttpGet("{id:int}")]
    public IActionResult GetMovieById(int id)
    {
        var movies = _context.Movies.FirstOrDefault(movie => movie.Id == id);
        if (movies == null)
            return NotFound($"Movie with ID {id} not found.");
        var movieDto = new MovieReadDto
        {
            Id = movies.Id,
            Title = movies.Title,
            Genre = movies.Genre,
            Rating = movies.Rating,
            ReleaseDate = movies.ReleaseDate
        };

        return Ok(movieDto);
    }

    // create a post
    [HttpPost("add")]
    public IActionResult AddMovie([FromBody] MovieCreateDto createDto)
    {
        if (createDto == null)
        {
            return BadRequest("Movie data is required.");
        }

        var newMovie = new Movie
        {
            Title = createDto.Title,
            Genre = createDto.Genre,
            Rating = createDto.Rating,
            ReleaseDate = createDto.ReleaseDate
        };

        _context.Movies.Add(newMovie);
        _context.SaveChanges();

        var movieDto = new MovieReadDto
        {
            Id = newMovie.Id,
            Title = newMovie.Title,
            Genre = newMovie.Genre,
            Rating = newMovie.Rating,
            ReleaseDate = newMovie.ReleaseDate
        };

        return CreatedAtAction(
            nameof(GetMovieById),
            new { id = newMovie.Id },
            movieDto
        );
    }

    // delete by id
    [HttpDelete("{by-id}")]
    public IActionResult DeleteMovie(int id)
    {
        var movie = _context.Movies.FirstOrDefault(m => m.Id == id);

        if (movie == null)
            return NotFound($"Movie with ID {id} not found.");

        _context.Movies.Remove(movie);
        _context.SaveChanges();

        return NoContent();
    }

    // delete by title
    [HttpDelete("delete-movie/{title}")]
        public IActionResult DeleteMovie(string title)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Title == title);

            if (movie == null)
                return NotFound($"Movie with title {title} not found.");

            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return NoContent();
        }

}
