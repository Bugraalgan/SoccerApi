using Project5ApiSoccer.WebApi.Enums;

namespace Project5ApiSoccer.WebApi.Dtos.MatchEventDtos
{
    public class ResultMatchEventDto
    {
        public int MatchEventId { get; set; }
        public int FixtureId { get; set; }

        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;

        public string PlayerName { get; set; } = string.Empty;
        public string? IncomingPlayerName { get; set; }

        public int Minute { get; set; }
        public int? AddedMinute { get; set; }

        public MatchEventType EventType { get; set; }
    }
}