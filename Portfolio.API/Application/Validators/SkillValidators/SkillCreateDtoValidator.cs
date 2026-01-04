using FluentValidation;
using Portfolio.API.Application.Dtos.SkillDtos;

namespace Portfolio.API.Application.Validators.SkillValidators
{
    public class SkillCreateDtoValidator : AbstractValidator<SkillCreateDto>
    {
        public SkillCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Skill name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Category is required.")
                .MaximumLength(50);
        }
    }
}
