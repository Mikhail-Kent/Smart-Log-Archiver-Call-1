using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Data;
using MovieApi.Models;

namespace MovieApi.Controllers
{
    [ApiController]
    [Route("api/actors")]
    public class ActorsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ActorsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var actors = _db.Actors.Select(a => new
            {
                a.Id,
                a.Name,
                a.BirthYear,
                moviesCount = a.MovieActors.Count
            }).ToList();

            return Ok(actors);
        }

        [HttpPost]
        public IActionResult Create(Actor actor)
        {
            if (string.IsNullOrEmpty(actor.Name) || actor.Name.Length > 100)
                return BadRequest("Invalid name");

            if (actor.BirthYear < 1900 || actor.BirthYear > 2010)
                return BadRequest("Invalid birth year");

            _db.Actors.Add(actor);
            _db.SaveChanges();

            return Created("", actor);
        }
    }
}
