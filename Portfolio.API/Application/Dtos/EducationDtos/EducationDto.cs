namespace Portfolio.API.Application.Dtos.EducationDtos
{
    public class EducationDto
    {
        public int Id { get; set; }
        public string School { get; set; } = string.Empty;
        public string Degree { get; set; } = string.Empty;
        public string Field { get; set; } = string.Empty;
        public int StartYear { get; set; }
        public int? EndYear { get; set; }
        public int Order { get; set; }
    }
}
