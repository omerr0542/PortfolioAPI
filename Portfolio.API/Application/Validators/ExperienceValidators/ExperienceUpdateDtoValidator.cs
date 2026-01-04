using FluentValidation;
using Portfolio.API.Application.Dtos.ExperienceDtos;

namespace Portfolio.API.Application.Validators.ExperienceValidators
{
    public class ExperienceUpdateDtoValidator : AbstractValidator<ExperienceUpdateDto>
    {
        public ExperienceUpdateDtoValidator()
        {
            Include(new ExperienceCreateDtoValidator());
        }
    }
}
