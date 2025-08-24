namespace Nananom_Farm.Models
{
    public abstract class BaseModel
    {
        public string Id { get; private set; } = Guid.NewGuid().ToString();
        public string CreatedAt { get; private set; } = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        public string UpdatedAt { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    }
}
