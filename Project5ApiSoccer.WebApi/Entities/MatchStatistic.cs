namespace Project5ApiSoccer.WebApi.Entities
{
    public class MatchStatistic
    {
        public int MatchStatisticId { get; set; }

        public int FixtureId { get; set; }
        public Fixture Fixture { get; set; } = null!;

        public int HomePossession { get; set; }
        public int AwayPossession { get; set; }

        public int HomeTotalShots { get; set; }
        public int AwayTotalShots { get; set; }

        public int HomeShotsOnTarget { get; set; }
        public int AwayShotsOnTarget { get; set; }

        public int HomeCorners { get; set; }
        public int AwayCorners { get; set; }

        public int HomeFouls { get; set; }
        public int AwayFouls { get; set; }
    }
}