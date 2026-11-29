using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Project5ApiSoccer.WebUI.Dtos.FixtureDtos;

namespace Project5ApiSoccer.WebUI.Models
{
    public class CreateFixtureViewModel
    {
        public CreateFixtureDto Fixture { get; set; } = new();

        [ValidateNever]
        public List<SelectListItem> Teams { get; set; } = new();

        [ValidateNever]
        public List<SelectListItem> Seasons { get; set; } = new();
    }
}