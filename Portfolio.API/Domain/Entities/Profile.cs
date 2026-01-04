namespace Portfolio.API.Domain.Entities
{
    public class Profile
    {
        public int Id { get; set; } // her zaman 1 olacak

        public string FullName { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string About { get; set; } = null!;
    }
}
