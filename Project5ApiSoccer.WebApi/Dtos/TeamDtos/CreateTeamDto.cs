using System.ComponentModel.DataAnnotations;

namespace Project5ApiSoccer.WebApi.Dtos.TeamDtos
{
    public class CreateTeamDto
    {
        [Required(ErrorMessage = "Takım adı zorunludur.")]
        public string TeamName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Logo adresi zorunludur.")]
        public string LogoUrl { get; set; } = string.Empty;
    }
}