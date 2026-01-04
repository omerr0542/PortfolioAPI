using FluentValidation;
using Portfolio.API.Application.Dtos.ProfileDtos;

namespace Portfolio.API.Application.Validators.ProfileValidators
{
    public class ProfileUpdateDtoValidator : AbstractValidator<ProfileUpdateDto>
    {
        public ProfileUpdateDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.About)
                .NotEmpty()
                .MaximumLength(3000);
        }
    }
}
