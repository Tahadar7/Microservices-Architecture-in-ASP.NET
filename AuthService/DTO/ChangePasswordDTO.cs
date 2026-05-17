using System.ComponentModel.DataAnnotations;

namespace AuthService.DTO
{
    public class ChangePasswordDTO
    {
        [MaxLength(255)]
        public string CurrentPassword { get; set; }
        [MaxLength(255)]
        public string NewPassword { get; set; }
    }
}
