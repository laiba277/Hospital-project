using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(1, 120)]
        public int Age { get; set; }

        [Required(ErrorMessage = "Disease is required")]
        [StringLength(100)]
        public string Disease { get; set; }

        [Required(ErrorMessage = "Doctor name is required")]
        [StringLength(100)]
        public string Doctor { get; set; }
    }
}