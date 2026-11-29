namespace Project5ApiSoccer.WebApi.Entities
{
    public class Team
    {
        public int TeamId { get; set; }

        public int? SportmonksId { get; set; }

        public string TeamName { get; set; } = string.Empty;

        public string LogoUrl { get; set; } = string.Empty;
    }
}