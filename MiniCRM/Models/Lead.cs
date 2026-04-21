using System.ComponentModel.DataAnnotations;

namespace MiniCRM.Models
{
    public class Lead
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Lead Name is required.")]
        [Display(Name = "Lead Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Mobile Number must contain only digits.")]
        [Display(Name = "Mobile Number")]
        public string Mobile { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Lead Source")]
        public string Source { get; set; } = "Website";

        [Required]
        public string Status { get; set; } = "New";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
