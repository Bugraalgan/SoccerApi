using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Project5ApiSoccer.WebUI.Dtos.MatchEventDtos;

namespace Project5ApiSoccer.WebUI.Models
{
    public class CreateMatchEventViewModel
    {
        public CreateMatchEventDto Event { get; set; } = new();

        [ValidateNever]
        public string MatchTitle { get; set; } = string.Empty;

        [ValidateNever]
        public List<SelectListItem> Teams { get; set; } = new();
    }
}