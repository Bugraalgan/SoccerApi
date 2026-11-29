namespace Project5ApiSoccer.WebApi.Dtos.StandingDtos
{
    public class ResultStandingDto
    {
        public int Position { get; set; }

        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;

        public int Played { get; set; }
        public int Won { get; set; }
        public int Drawn { get; set; }
        public int Lost { get; set; }

        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }

        public int GoalDifference => GoalsFor - GoalsAgainst;

        public int Points => Won * 3 + Drawn;

        public List<string> LastFiveForm { get; set; } = new();
    }
}