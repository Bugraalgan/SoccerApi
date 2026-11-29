using Project5ApiSoccer.WebUI.Dtos.FixtureDtos;

namespace Project5ApiSoccer.WebUI.Models
{
    public class FixtureListViewModel
    {
        public int SelectedWeek { get; set; }

        public int? NextWeek { get; set; }

        public List<ResultFixtureDto> Fixtures { get; set; } = new();
    }
}