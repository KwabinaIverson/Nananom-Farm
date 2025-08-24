using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Nananom_Farm.Models
{
    public class Service : BaseModel
    {
        [Required(ErrorMessage = "Servicename is required."), MinLength(5), MaxLength(50)]
        public string? Servicename { get; set; }

        [Required(ErrorMessage = "Description is required."), MinLength(10), MaxLength(200)]
        public string? Description { get; set; }

        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        [JsonIgnore]
        public Users? CreatedBy { get; set; }
    }
}
