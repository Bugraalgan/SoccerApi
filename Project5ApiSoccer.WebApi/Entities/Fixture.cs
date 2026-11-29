using Project5ApiSoccer.WebApi.Enums;

namespace Project5ApiSoccer.WebApi.Entities
{
    public class Fixture
    {
        public int FixtureId { get; set; }

        public int? SportmonksId { get; set; }
        public int? SeasonId { get; set; }
        public Season? Season { get; set; }
        public int WeekNumber { get; set; }

        public int HomeTeamId { get; set; }
        public Team HomeTeam { get; set; } = null!;

        public int AwayTeamId { get; set; }
        public Team AwayTeam { get; set; } = null!;

        public int? HomeHalfTimeScore { get; set; }
        public int? AwayHalfTimeScore { get; set; }

        public int? HomeFullTimeScore { get; set; }
        public int? AwayFullTimeScore { get; set; }

        public string StadiumName { get; set; } = string.Empty;

        public DateTime MatchDate { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public MatchStatus Status { get; set; } = MatchStatus.NotStarted;
    }
}