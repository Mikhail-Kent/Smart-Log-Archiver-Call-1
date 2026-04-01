using System.Collections.Generic;

namespace MovieApi.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }
        public string Description { get; set; }
        public List<MovieActor> MovieActors { get; set; } = new();
    }
}
