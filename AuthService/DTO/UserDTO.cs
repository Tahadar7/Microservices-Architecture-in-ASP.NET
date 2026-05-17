using System.ComponentModel.DataAnnotations;

namespace AuthService.DTO
{
    public class UserDTO
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public required string Name { get; set; }
        [MaxLength(100)]
        [EmailAddress]
        public required string Email { get; set; }
        [MaxLength(15)]
        [Phone]
        public string? PhoneNumber { get; set; }
        [MaxLength(255)]
        [Required]
        public string Password { get; set; }
        public string? City { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public DateTime CreatedDate { get; set; }

        public string Role { get; set; } = "User";
    }
}
