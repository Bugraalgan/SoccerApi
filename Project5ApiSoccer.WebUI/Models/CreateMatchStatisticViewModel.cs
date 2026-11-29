using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Project5ApiSoccer.WebUI.Dtos.MatchStatisticDtos;

namespace Project5ApiSoccer.WebUI.Models
{
    public class CreateMatchStatisticViewModel
    {
        public CreateMatchStatisticDto Statistic { get; set; } = new();

        [ValidateNever]
        public string MatchTitle { get; set; } = string.Empty;

        [ValidateNever]
        public string HomeTeamName { get; set; } = string.Empty;

        [ValidateNever]
        public string AwayTeamName { get; set; } = string.Empty;
    }
}