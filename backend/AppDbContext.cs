using System.Collections.Generic;
using System.Security.Principal;
using BulletPointManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BulletPointManager
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        public DbSet<BulletPoint> BulletPoints { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BulletPoint>(entity =>
            {
                // Create a GIN index on the search vector for better performance
                // GIN = Generalized Inverted Index (optimized for full text search)
                entity.HasIndex(a => a.SearchVector)
                    .HasMethod("GIN");

                // Create a GENERATED ALWAYS column for the search vector
                // This automatically updates whenever Title or Content changes
                entity.Property(a => a.SearchVector)
                    .HasComputedColumnSql(
                        "to_tsvector('simple', coalesce(\"NormalizedStatement\", '') || ' ')",
                        stored: true);
            });
        }
    }
}
