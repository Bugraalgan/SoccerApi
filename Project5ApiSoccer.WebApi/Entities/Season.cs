namespace Project5ApiSoccer.WebApi.Entities
{
    public class Season
    {
        public int SeasonId { get; set; }

        public string SeasonName { get; set; } = string.Empty;

        public List<Fixture> Fixtures { get; set; } = new();
    }
}