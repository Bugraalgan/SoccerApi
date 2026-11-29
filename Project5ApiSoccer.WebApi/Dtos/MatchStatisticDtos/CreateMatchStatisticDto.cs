using System.ComponentModel.DataAnnotations;

namespace Project5ApiSoccer.WebApi.Dtos.MatchStatisticDtos
{
    public class CreateMatchStatisticDto : IValidatableObject
    {
        [Range(1, int.MaxValue)]
        public int FixtureId { get; set; }

        [Range(0, 100)]
        public int HomePossession { get; set; }

        [Range(0, 100)]
        public int AwayPossession { get; set; }

        [Range(0, int.MaxValue)]
        public int HomeTotalShots { get; set; }

        [Range(0, int.MaxValue)]
        public int AwayTotalShots { get; set; }

        [Range(0, int.MaxValue)]
        public int HomeShotsOnTarget { get; set; }

        [Range(0, int.MaxValue)]
        public int AwayShotsOnTarget { get; set; }

        [Range(0, int.MaxValue)]
        public int HomeCorners { get; set; }

        [Range(0, int.MaxValue)]
        public int AwayCorners { get; set; }

        [Range(0, int.MaxValue)]
        public int HomeFouls { get; set; }

        [Range(0, int.MaxValue)]
        public int AwayFouls { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (HomePossession + AwayPossession != 100)
            {
                yield return new ValidationResult(
                    "Topa sahip olma yüzdelerinin toplamı 100 olmalıdır.",
                    new[] { nameof(HomePossession), nameof(AwayPossession) });
            }

            if (HomeShotsOnTarget > HomeTotalShots)
            {
                yield return new ValidationResult(
                    "Ev sahibinin isabetli şutu toplam şutundan fazla olamaz.",
                    new[] { nameof(HomeShotsOnTarget), nameof(HomeTotalShots) });
            }

            if (AwayShotsOnTarget > AwayTotalShots)
            {
                yield return new ValidationResult(
                    "Deplasmanın isabetli şutu toplam şutundan fazla olamaz.",
                    new[] { nameof(AwayShotsOnTarget), nameof(AwayTotalShots) });
            }
        }
    }
}