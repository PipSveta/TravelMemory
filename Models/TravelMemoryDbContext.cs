using System.Data.Entity;

namespace TravelMemory.Models
{
    public class TravelMemoryDbContext : DbContext
    {
        static TravelMemoryDbContext()
        {
            Database.SetInitializer<TravelMemoryDbContext>(null);
        }

        public TravelMemoryDbContext()
            : base("name=TravelMemoryDb")
        {
        }

        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<VisitDate> VisitDates { get; set; }
        public DbSet<MediaItem> MediaItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");

            modelBuilder.Entity<Country>()
                .HasMany(c => c.Cities)
                .WithRequired(ci => ci.Country)
                .HasForeignKey(ci => ci.CountryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<City>()
                .HasMany(ci => ci.VisitDates)
                .WithRequired(vd => vd.City)
                .HasForeignKey(vd => vd.CityId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<VisitDate>()
                .HasMany(vd => vd.MediaItems)
                .WithRequired(m => m.VisitDate)
                .HasForeignKey(m => m.VisitDateId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}