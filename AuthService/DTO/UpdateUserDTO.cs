using System.ComponentModel.DataAnnotations;

namespace AuthService.DTO
{
    public class UpdateUserDTO
    {
        [MaxLength(100)]
        public string? Name { get; set; }
        [MaxLength(100)]
        [EmailAddress]
        public string? Email { get; set; }
        [MaxLength(15)]
        [Phone]
        public string? PhoneNumber { get; set; }
        public string? City { get; set; }
        public DateOnly? DateOfBirth { get; set; }
    }
}
