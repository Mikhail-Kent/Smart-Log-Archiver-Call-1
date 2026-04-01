using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.Models;

namespace MovieApi.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public MoviesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var movies = _db.Movies
                .Include(m => m.MovieActors)
                .ThenInclude(ma => ma.Actor)
                .Select(m => new
                {
                    m.Id,
                    m.Title,
                    m.Year,
                    m.Genre,
                    actors = m.MovieActors.Select(ma => new
                    {
                        ma.ActorId,
                        ma.Actor.Name
                    })
                }).ToList();

            return Ok(movies);
        }

        public class CreateMovieDto
        {
            public string Title { get; set; }
            public int Year { get; set; }
            public string Genre { get; set; }
            public string Description { get; set; }
            public List<ActorDto> Actors { get; set; } = new();
        }

        public class ActorDto
        {
            public int ActorId { get; set; }
            public string Role { get; set; }
        }

        [HttpPost]
        public IActionResult Create(CreateMovieDto dto)
        {
            if (string.IsNullOrEmpty(dto.Title) || dto.Title.Length > 100)
                return BadRequest("Invalid title");

            if (dto.Year < 1900 || dto.Year > 2030)
                return BadRequest("Invalid year");

            var movie = new Movie
            {
                Title = dto.Title,
                Year = dto.Year,
                Genre = dto.Genre,
                Description = dto.Description
            };

            foreach (var a in dto.Actors)
            {
                var actor = _db.Actors.Find(a.ActorId);
                if (actor == null)
                    return BadRequest("Actor not found");

                movie.MovieActors.Add(new MovieActor
                {
                    ActorId = a.ActorId,
                    Role = a.Role
                });
            }

            _db.Movies.Add(movie);
            _db.SaveChanges();

            return Created("", movie);
        }
    }
}
