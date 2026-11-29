using System.ComponentModel.DataAnnotations;
using Project5ApiSoccer.WebUI.Enums;

namespace Project5ApiSoccer.WebUI.Dtos.FixtureDtos
{
    public class CreateFixtureDto : IValidatableObject
    {
        [Range(1, int.MaxValue, ErrorMessage = "Sezon seçilmelidir.")]
        public int SeasonId { get; set; }

        [Range(1, 38, ErrorMessage = "Hafta 1 ile 38 arasında olmalıdır.")]
        public int WeekNumber { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Ev sahibi takım seçilmelidir.")]
        public int HomeTeamId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Deplasman takımı seçilmelidir.")]
        public int AwayTeamId { get; set; }

        [Range(0, int.MaxValue)]
        public int? HomeHalfTimeScore { get; set; }

        [Range(0, int.MaxValue)]
        public int? AwayHalfTimeScore { get; set; }

        [Range(0, int.MaxValue)]
        public int? HomeFullTimeScore { get; set; }

        [Range(0, int.MaxValue)]
        public int? AwayFullTimeScore { get; set; }

        [Required(ErrorMessage = "Stadyum adı zorunludur.")]
        public string StadiumName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Maç tarihi zorunludur.")]
        public DateTime? MatchDate { get; set; }

        public string? ImageUrl { get; set; }

        [EnumDataType(typeof(MatchStatus))]
        public MatchStatus Status { get; set; } = MatchStatus.NotStarted;

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (HomeTeamId == AwayTeamId)
            {
                yield return new ValidationResult(
                    "Ev sahibi ve deplasman takımı aynı olamaz.",
                    new[] { nameof(HomeTeamId), nameof(AwayTeamId) });
            }

            if (Status == MatchStatus.Completed &&
                (!HomeFullTimeScore.HasValue ||
                 !AwayFullTimeScore.HasValue))
            {
                yield return new ValidationResult(
                    "Tamamlanan maçın iki takım için de maç sonu skoru girilmelidir.",
                    new[]
                    {
                        nameof(HomeFullTimeScore),
                        nameof(AwayFullTimeScore)
                    });
            }

            if (Status == MatchStatus.NotStarted &&
                (HomeHalfTimeScore.HasValue ||
                 AwayHalfTimeScore.HasValue ||
                 HomeFullTimeScore.HasValue ||
                 AwayFullTimeScore.HasValue))
            {
                yield return new ValidationResult(
                    "Henüz oynanmamış maç için skor girilemez.",
                    new[] { nameof(Status) });
            }
        }
    }
}