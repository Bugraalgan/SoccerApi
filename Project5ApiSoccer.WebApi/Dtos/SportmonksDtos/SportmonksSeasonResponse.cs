using System.Text.Json.Serialization;

namespace Project5ApiSoccer.WebApi.Dtos.SportmonksDtos
{
    public class SportmonksSeasonResponse
    {
        [JsonPropertyName("data")]
        public SportmonksSeasonDto? Data { get; set; }
    }

    public class SportmonksSeasonDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("fixtures")]
        public List<SportmonksFixtureDto> Fixtures { get; set; } = new();
    }

    public class SportmonksFixtureDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("season_id")]
        public int SeasonId { get; set; }

        [JsonPropertyName("league_id")]
        public int LeagueId { get; set; }

        [JsonPropertyName("state_id")]
        public int StateId { get; set; }

        [JsonPropertyName("starting_at_timestamp")]
        public long? StartingAtTimestamp { get; set; }

        [JsonPropertyName("participants")]
        public List<SportmonksParticipantDto> Participants { get; set; } = new();

        [JsonPropertyName("scores")]
        public List<SportmonksScoreDto> Scores { get; set; } = new();

        [JsonPropertyName("round")]
        public SportmonksRoundDto? Round { get; set; }

        [JsonPropertyName("venue")]
        public SportmonksVenueDto? Venue { get; set; }
    }

    public class SportmonksParticipantDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("meta")]
        public SportmonksParticipantMetaDto? Meta { get; set; }
    }

    public class SportmonksParticipantMetaDto
    {
        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;
    }

    public class SportmonksScoreDto
    {
        [JsonPropertyName("participant_id")]
        public int ParticipantId { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("score")]
        public SportmonksScoreValueDto? Score { get; set; }
    }

    public class SportmonksScoreValueDto
    {
        [JsonPropertyName("goals")]
        public int? Goals { get; set; }
    }

    public class SportmonksRoundDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }

    public class SportmonksVenueDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("image_path")]
        public string? ImagePath { get; set; }
    }
}