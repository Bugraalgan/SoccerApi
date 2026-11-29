using Project5ApiSoccer.WebUI.Dtos.FixtureDtos;
using Project5ApiSoccer.WebUI.Dtos.MatchEventDtos;
using Project5ApiSoccer.WebUI.Dtos.MatchStatisticDtos;

namespace Project5ApiSoccer.WebUI.Models
{
    public class FixtureDetailViewModel
    {
        public ResultFixtureDto Fixture { get; set; } = new();

        public List<ResultMatchEventDto> Events { get; set; } = new();

        public ResultMatchStatisticDto? Statistics { get; set; }
    }
}