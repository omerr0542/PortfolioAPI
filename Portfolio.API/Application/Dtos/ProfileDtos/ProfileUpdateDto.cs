namespace Portfolio.API.Application.Dtos.ProfileDtos
{
    public class ProfileUpdateDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string About { get; set; } = string.Empty;
    }
}
