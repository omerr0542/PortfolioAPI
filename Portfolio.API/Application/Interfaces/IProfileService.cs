using Portfolio.API.Application.Dtos.ProfileDtos;

namespace Portfolio.API.Application.Interfaces;

public interface IProfileService
{
    Task<ProfileAggregateDto> GetProfileAsync();
    Task UpdateAsync(ProfileUpdateDto dto);
}
