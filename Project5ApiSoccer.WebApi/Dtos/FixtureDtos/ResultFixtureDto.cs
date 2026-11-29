using Project5ApiSoccer.WebApi.Enums;

namespace Project5ApiSoccer.WebApi.Dtos.FixtureDtos
{
    public class ResultFixtureDto
    {
        public int FixtureId { get; set; }
        public int WeekNumber { get; set; }

        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }

        public string HomeTeamName { get; set; } = string.Empty;
        public string AwayTeamName { get; set; } = string.Empty;

        public string HomeTeamLogoUrl { get; set; } = string.Empty;
        public string AwayTeamLogoUrl { get; set; } = string.Empty;

        public int? HomeHalfTimeScore { get; set; }
        public int? AwayHalfTimeScore { get; set; }

        public int? HomeFullTimeScore { get; set; }
        public int? AwayFullTimeScore { get; set; }

        public string StadiumName { get; set; } = string.Empty;
        public DateTime MatchDate { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public MatchStatus Status { get; set; }
    }
}