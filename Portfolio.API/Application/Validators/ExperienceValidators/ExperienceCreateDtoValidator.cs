using FluentValidation;
using Portfolio.API.Application.Dtos.ExperienceDtos;

namespace Portfolio.API.Application.Validators.ExperienceValidators
{
    public class ExperienceCreateDtoValidator : AbstractValidator<ExperienceCreateDto>
    {
        public ExperienceCreateDtoValidator()
        {
            RuleFor(x => x.Company)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Role)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(2000);

            RuleFor(x => x.StartYear)
                .GreaterThan(1950)
                .LessThanOrEqualTo(DateTime.UtcNow.Year);

            RuleFor(x => x.EndYear)
                .Must((dto, endYear) =>
                    !endYear.HasValue || endYear >= dto.StartYear)
                .WithMessage("EndYear cannot be earlier than StartYear.");
        }
    }
}
