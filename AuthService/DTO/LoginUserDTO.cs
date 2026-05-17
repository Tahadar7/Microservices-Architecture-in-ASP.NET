using System.ComponentModel.DataAnnotations;

namespace AuthService.DTO
{
    public class LoginUserDTO
    {
        [MaxLength(100)]
        [EmailAddress]
        public required string Email { get; set; }
        [MaxLength(255)]
        public string Password { get; set; }
    }

}
