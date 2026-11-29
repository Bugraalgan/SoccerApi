using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Entities;

namespace Project5ApiSoccer.WebApi.Context
{
    public class ApiContext : DbContext
    {
        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-H54G592\\SQLEXPRESS;Initial Catalog=Project5ApiSoccerDb;Integrated Security=True;TrustServerCertificate=True;"
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Fixture>()
                .HasOne(fixture => fixture.HomeTeam)
                .WithMany()
                .HasForeignKey(fixture => fixture.HomeTeamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Fixture>()
                .HasOne(fixture => fixture.AwayTeam)
                .WithMany()
                .HasForeignKey(fixture => fixture.AwayTeamId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<MatchEvent>()
                .HasOne(matchEvent => matchEvent.Fixture)
                .WithMany()
                .HasForeignKey(matchEvent => matchEvent.FixtureId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MatchEvent>()
                .HasOne(matchEvent => matchEvent.Team)
                .WithMany()
                .HasForeignKey(matchEvent => matchEvent.TeamId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<MatchStatistic>()
                .HasOne(statistic => statistic.Fixture)
                .WithOne()
                .HasForeignKey<MatchStatistic>(statistic => statistic.FixtureId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Fixture>()
                .HasOne(fixture => fixture.Season)
                .WithMany(season => season.Fixtures)
                .HasForeignKey(fixture => fixture.SeasonId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Team>()
                .HasIndex(team => team.SportmonksId)
                .IsUnique()
                .HasFilter("[SportmonksId] IS NOT NULL");
            modelBuilder.Entity<Fixture>()
                .HasIndex(fixture => fixture.SportmonksId)
                .IsUnique()
                .HasFilter("[SportmonksId] IS NOT NULL");
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Fixture> Fixtures { get; set; }
        public DbSet<MatchEvent> MatchEvents { get; set; }
        public DbSet<MatchStatistic> MatchStatistics { get; set; }

        public DbSet<Season> Seasons { get; set; }
    }
}