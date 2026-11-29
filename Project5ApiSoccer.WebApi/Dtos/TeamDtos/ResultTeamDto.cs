namespace Project5ApiSoccer.WebApi.Dtos.TeamDtos
{
    public class ResultTeamDto
    {
        public int TeamId { get; set; }

        public string TeamName { get; set; } = string.Empty;

        public string LogoUrl { get; set; } = string.Empty;
    }
}