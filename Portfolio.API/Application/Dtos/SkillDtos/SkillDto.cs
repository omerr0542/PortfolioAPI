namespace Portfolio.API.Application.Dtos.SkillDtos
{
    public class SkillDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Backend, Frontend, Tools
    }
}
