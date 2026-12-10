namespace MovieDetailsBackend.Data.Entities
{
    using System.Collections.Generic;

    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string ImdbId { get; set; }

        public string Language { get; set; }

        public string Location { get; set; }

        public string Plot { get; set; }

        public string Poster { get; set; }

        public List<string> SoundEffects { get; set; } = new();

        public List<string> Stills { get; set; } = new();

        public string ListingType { get; set; }

        public string ImdbRating { get; set; }
    }
}
