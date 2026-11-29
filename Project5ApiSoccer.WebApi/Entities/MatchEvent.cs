using Project5ApiSoccer.WebApi.Enums;

namespace Project5ApiSoccer.WebApi.Entities
{
    public class MatchEvent
    {
        public int MatchEventId { get; set; }

        public int FixtureId { get; set; }
        public Fixture Fixture { get; set; } = null!;

        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;

        public string PlayerName { get; set; } = string.Empty;

        public int Minute { get; set; }
        public int? AddedMinute { get; set; }

        public MatchEventType EventType { get; set; }

        public string? IncomingPlayerName { get; set; }
    }
}