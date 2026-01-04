using FluentValidation;
using Portfolio.API.Application.Dtos.SkillDtos;

namespace Portfolio.API.Application.Validators.SkillValidators
{
    public class SkillUpdateDtoValidator : AbstractValidator<SkillUpdateDto>
    {
        public SkillUpdateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Category)
                .NotEmpty()
                .MaximumLength(50);
        }
    }
}
