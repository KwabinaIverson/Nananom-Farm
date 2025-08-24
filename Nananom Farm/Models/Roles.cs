namespace Nananom_Farm.Models
{
    public class Roles : BaseModel
    {
        public required string? Name { get; set; }

        public string? Description { get; set; }
        public required ICollection<Users> Users { get; set; }
    }
}
