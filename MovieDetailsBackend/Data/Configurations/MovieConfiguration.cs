namespace MovieDetailsBackend.Data.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using MovieDetailsBackend.Data.Entities;

    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.ToTable("movie");

            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).HasColumnName("id").UseIdentityByDefaultColumn();

            builder.Property(m => m.Title).HasMaxLength(200).IsRequired();
            builder.Property(m => m.ImdbId).HasMaxLength(20);
            builder.Property(m => m.Language).HasMaxLength(50);
            builder.Property(m => m.Location).HasMaxLength(100);
            builder.Property(m => m.Plot);
            builder.Property(m => m.Poster).HasMaxLength(500);
            builder.Property(m => m.SoundEffects).HasColumnType("text[]");
            builder.Property(m => m.Stills).HasColumnType("text[]");
            builder.Property(m => m.ListingType).HasMaxLength(50);
            builder.Property(m => m.ImdbRating).HasMaxLength(10);

            // Title is the lookup key for GetMovieInformation.
            builder.HasIndex(m => m.Title).IsUnique();

            // Not unique: the original movies.json has a duplicate imdbID (tt1201607).
            builder.HasIndex(m => m.ImdbId);
        }
    }
}
