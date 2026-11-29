using System.ComponentModel.DataAnnotations;
using Project5ApiSoccer.WebApi.Enums;

namespace Project5ApiSoccer.WebApi.Dtos.MatchEventDtos
{
    public class CreateMatchEventDto : IValidatableObject
    {
        [Range(1, int.MaxValue)]
        public int FixtureId { get; set; }

        [Range(1, int.MaxValue)]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Oyuncu adı zorunludur.")]
        public string PlayerName { get; set; } = string.Empty;

        [Range(1, 90, ErrorMessage = "Dakika 1 ile 90 arasında olmalıdır.")]
        public int Minute { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "İlave dakika en az 1 olmalıdır.")]
        public int? AddedMinute { get; set; }

        [Required(ErrorMessage = "Olay türü seçilmelidir.")]
        [EnumDataType(typeof(MatchEventType))]
        public MatchEventType? EventType { get; set; }

        public string? IncomingPlayerName { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (AddedMinute.HasValue && Minute != 45 && Minute != 90)
            {
                yield return new ValidationResult(
                    "İlave dakika yalnızca 45 veya 90. dakika için girilebilir.",
                    new[] { nameof(Minute), nameof(AddedMinute) });
            }

            if (EventType == MatchEventType.Substitution)
            {
                if (string.IsNullOrWhiteSpace(IncomingPlayerName))
                {
                    yield return new ValidationResult(
                        "Oyuncu değişikliğinde oyuna giren oyuncunun adı zorunludur.",
                        new[] { nameof(IncomingPlayerName) });
                }
            }
            else if (!string.IsNullOrWhiteSpace(IncomingPlayerName))
            {
                yield return new ValidationResult(
                    "Oyuna giren oyuncu yalnızca oyuncu değişikliğinde belirtilmelidir.",
                    new[] { nameof(IncomingPlayerName) });
            }
        }
    }
}