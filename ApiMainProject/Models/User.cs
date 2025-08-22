using System.ComponentModel.DataAnnotations;

namespace ApiMainProject.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; } //pk

        [Required]
        [MaxLength(50)]
        public string? UserName { get; set; }

        [Required]

        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }    
        public string? Role  { get; set; }

    }
}
