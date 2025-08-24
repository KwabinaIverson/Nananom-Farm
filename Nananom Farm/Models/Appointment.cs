using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Nananom_Farm.Models
{
    public class Appointment : BaseModel
    {
        [Required(ErrorMessage = "Appointment date is required")]
        public string? AppointmentDate { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title can't be longer than 100 characters")]
        public string? AppointmentTitle { get; set; }

        [JsonIgnore]
        public string? AppointmentStatus { get; set; }

        [StringLength(500, ErrorMessage = "Description can't exceed 500 characters")]
        public string? AppointmentDescription { get; set; }

        [Required]
        [RegularExpression(@"^(?:\+233|0)[0-9]{9}$",
            ErrorMessage = "Invalid Ghanaian phone number")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string? UserPhoneNumber { get; set; }

        public string? UserId { get; set; }

        [JsonIgnore]
        public virtual Users? User { get; set; }
    }
}