using System.ComponentModel.DataAnnotations;

namespace UserFormExercise.Models
{
    public class UserModel
    {
        [Required]
        public string Name { get; set; }

        public string Address { get; set; }

        [Range(0, 120)]
        public int Age { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}