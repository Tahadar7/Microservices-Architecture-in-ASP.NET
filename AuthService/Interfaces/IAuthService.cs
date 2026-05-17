using AuthService.DTO;
using GenericResponse;

namespace AuthService.Interfaces
{
    public interface IAuthService
    {
        Task<Result<string>> RegisterUser(UserDTO userdto);
        Task<Result<TokenDTO>> LoginUser(LoginUserDTO dto);
        Task<Result<string>> UpdateUser(int userId, UpdateUserDTO dto);
        Task<Result<string>> DeleteUser(int userId);
        Task<Result<string>> ChangePassword(int userId, ChangePasswordDTO dto);
        Task<Result<CurrentUserDTO>> GetCurrentUser(int userId);
        Task<Result<CurrentUserDTO>> GetUserByIdForAdmin(int userId);
        Task<Result<string>> DeleteUserByAdmin(int userId);
        Task<Result<string>> AssignRole(int userId, AssignRoleDTO dto);
        Task<Result<List<CurrentUserDTO>>> GetAllUsers();
    }
}
