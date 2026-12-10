namespace MovieDetailsBackend.Services
{
    using Microsoft.EntityFrameworkCore;
    using MovieDetailsBackend.Data;
    using MovieDetailsBackend.Data.Entities;
    using MovieDetailsBackend.Models;
    using System.Linq;
    using System.Threading.Tasks;

    public class Repository(MoviesDbContext dbContext) : IRepository
    {
        public async Task<MoviesList> GetMoviesDetails()
        {
            var movies = await dbContext.Movies
                .AsNoTracking()
                .OrderBy(m => m.Id)
                .ToListAsync();

            return new MoviesList { Movies = movies.Select(ToMovieInformation).ToList() };
        }

        public async Task<MovieInformation> GetMovieDetailsByTitle(string title)
        {
            var movie = await dbContext.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Title == title);

            return movie is null ? null : ToMovieInformation(movie);
        }

        private static MovieInformation ToMovieInformation(Movie movie) => new()
        {
            Title = movie.Title,
            ImdbID = movie.ImdbId,
            Language = movie.Language,
            Location = movie.Location,
            Plot = movie.Plot,
            Poster = movie.Poster,
            SoundEffects = movie.SoundEffects,
            Stills = movie.Stills,
            ListingType = movie.ListingType,
            ImdbRating = movie.ImdbRating,
        };
    }
}
