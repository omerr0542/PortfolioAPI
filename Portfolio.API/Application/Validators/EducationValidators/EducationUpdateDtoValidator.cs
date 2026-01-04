using FluentValidation;
using Portfolio.API.Application.Dtos;

namespace Portfolio.API.Application.Validators.EducationValidators
{
    public class EducationUpdateDtoValidator
         : AbstractValidator<EducationUpdateDto>
    {
        public EducationUpdateDtoValidator()
        {
            RuleFor(x => x.School)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Degree)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Field)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.StartYear)
                .GreaterThan(1950)
                .LessThanOrEqualTo(DateTime.UtcNow.Year);

            RuleFor(x => x.EndYear)
                .Must((dto, endYear) =>
                    !endYear.HasValue || endYear >= dto.StartYear)
                .WithMessage("EndYear cannot be earlier than StartYear.");

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0);
        }
    }
}
