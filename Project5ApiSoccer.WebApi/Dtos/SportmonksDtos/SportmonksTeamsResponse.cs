using System.Text.Json.Serialization;

namespace Project5ApiSoccer.WebApi.Dtos.SportmonksDtos
{
    public class SportmonksTeamsResponse
    {
        [JsonPropertyName("data")]
        public List<SportmonksTeamDto> Data { get; set; } = new();
    }

    public class SportmonksTeamDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("image_path")]
        public string? ImagePath { get; set; }
    }
}