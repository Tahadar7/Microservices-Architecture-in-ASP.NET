using AuthService.Data;
using AuthService.Entities;
using Microsoft.EntityFrameworkCore;
using AuthService.Interfaces;
using AuthService.DTO;
using GenericResponse;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace AuthService.Services
{
    public class AuthService(AuthDbContext context, IConfiguration configuration) : IAuthService
    {
        public async Task<Result<string>> RegisterUser(UserDTO userdto)
        {
            if (userdto == null || string.IsNullOrEmpty(userdto.Email) || string.IsNullOrEmpty(userdto.Password) || string.IsNullOrEmpty(userdto.Name))
            {
                return Result<string>.Failure("Invalid user data. Name, Email, and Password are required.",400);   // Bad Request
            }

            var existingUser = await context.Users.AnyAsync(u => u.Email == userdto.Email);
            if (existingUser)
            {
                return Result<string>.Failure("User with the same email already exists.", 409);  // Conflict
            }

            var newUser = new User
            {
                Name = userdto.Name,
                Email = userdto.Email,
                PhoneNumber = userdto.PhoneNumber,
                Password = BCrypt.Net.BCrypt.HashPassword(userdto.Password),
                City = userdto.City,
                DateOfBirth = userdto.DateOfBirth,
                CreatedDate = DateTime.UtcNow,
                Role = "User"
            };

            context.Users.Add(newUser);
            await context.SaveChangesAsync();
            return Result<string>.Success(newUser.Id.ToString(), "User registered successfully.", 200);  // OK
        }
        public async Task<Result<TokenDTO>> LoginUser(LoginUserDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                return Result<TokenDTO>.Failure("Invalid User Data, Email and Password are required.", 400);  // Bad Request
            }

            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
            {
                return Result<TokenDTO>.Failure("User not found.", 404);   // Not Found
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

            if (!isPasswordValid)
            {
                return Result<TokenDTO>.Failure("Incorrect Password.", 401);   // Unauthorized
            }

            var token = GenerateToken(user.Id, user.Name, user.Email, user.Role);

            return Result<TokenDTO>.Success(new TokenDTO { Token = token }, "User Login Successfully.", 200);  // OK
        }

        public async Task<Result<string>> UpdateUser(int userId, UpdateUserDTO dto)
        {
            if (dto == null)
            {
                return Result<string>.Failure("User data is required.", 400);  // Bad Request
            }

            if (string.IsNullOrWhiteSpace(dto.Email) &&
                string.IsNullOrWhiteSpace(dto.PhoneNumber) &&
                string.IsNullOrWhiteSpace(dto.Name) &&
                string.IsNullOrWhiteSpace(dto.City) &&
                dto.DateOfBirth == null
                )
            {
                return Result<string>.Failure("No fields provided to update", 400); 
            }
            var user = await context.Users.FindAsync(userId);

            if (user == null)
            {
                return Result<string>.Failure("User not found.", 404);  // Not Found
            }

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var emailExists = await context.Users.AnyAsync(
                    u => u.Email == dto.Email && u.Id != userId); // same email for different user check

                if (emailExists)
                    return Result<string>.Failure("Email already exists.", 409);
            }

            user.Name = string.IsNullOrWhiteSpace(dto.Name) ? user.Name : dto.Name;
            user.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? user.PhoneNumber : dto.PhoneNumber;
            user.Email = string.IsNullOrWhiteSpace(dto.Email) ? user.Email : dto.Email;
            user.City = string.IsNullOrWhiteSpace(dto.City) ? user.City : dto.City;
            user.DateOfBirth = dto.DateOfBirth ?? user.DateOfBirth;

            context.Users.Update(user);
            await context.SaveChangesAsync();

            return Result<string>.Success(user.Id.ToString(), "User updated successfully.", 200);  // OK
        }

        public async Task<Result<string>> DeleteUser(int userId)
        {
            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return Result<string>.Failure("User not found.", 404);  // Not Found
            }

            context.Users.Remove(user);
            await context.SaveChangesAsync();

            return Result<string>.Success(user.Id.ToString(), "User deleted successfully.", 200);  // OK
         }

        public async Task<Result<CurrentUserDTO>> GetCurrentUser(int userId)
        {
            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return Result<CurrentUserDTO>.Failure("User not found.", 404); // Not Found
            }
            var userdata = new CurrentUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                City = user.City,
                DateOfBirth = user.DateOfBirth,
                CreatedDate = user.CreatedDate
            };
            return Result<CurrentUserDTO>.Success(userdata, "User retrieved successfully.", 200);  // OK
        }

        public async Task<Result<string>> ChangePassword(int userId, ChangePasswordDTO dto)
        {
            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return Result<string>.Failure("User not found.", 400);  // Bad Request
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.Password);
            if (!isPasswordValid)
            {
                return Result<string>.Failure("Password is incorrect.", 401); // Unauthorized
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            context.Users.Update(user);
            await context.SaveChangesAsync();
            return Result<string>.Success(user.Id.ToString(), "Password changed successfully.", 200);  // OK
        }

        public async Task<Result<List<CurrentUserDTO>>> GetAllUsers()
        {
            var userslist = await context.Users.AsNoTracking().Select(user => new CurrentUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                City = user.City,
                DateOfBirth = user.DateOfBirth,
                CreatedDate = user.CreatedDate,
                Role = user.Role
            }).ToListAsync();
            
            return Result<List<CurrentUserDTO>>.Success(userslist, "Users retrieved successfully.", 200);  // OK
        }
        public async Task<Result<string>> AssignRole(int userId, AssignRoleDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Role) || 
                !string.Equals(dto.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return Result<string>.Failure("Role is required and must be 'Admin'.", 400);  // Bad Request
            }

            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return Result<string>.Failure("User not found.", 404);  // Not Found
            }

            if (user.Role == "Admin")
            {
                return Result<string>.Failure("User is already an Admin.", 409);  // Conflict
            }
            user.Role = dto.Role;

            context.Users.Update(user);
            await context.SaveChangesAsync();
            return Result<string>.Success(user.Id.ToString(), "Role assigned successfully.", 200);  // OK
        }
        public async Task<Result<CurrentUserDTO>> GetUserByIdForAdmin(int userId)
        {
            if (userId <= 0)
            {
                return Result<CurrentUserDTO>.Failure("Invalid User ID.", 400);  // Bad Request
            }

            var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                return Result<CurrentUserDTO>.Failure("User not found.", 404);  // Not Found
            }
            var userdata = new CurrentUserDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                City = user.City,
                DateOfBirth = user.DateOfBirth,
                CreatedDate = user.CreatedDate,
                Role = user.Role
            };
            return Result<CurrentUserDTO>.Success(userdata, "User retrieved successfully.", 200);  // OK
        }

        public async Task<Result<string>> DeleteUserByAdmin(int userId)
        {
            if (userId <= 0)
            {
                return Result<string>.Failure("Invalid User ID.", 400);  // Bad Request
            }

            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return Result<string>.Failure("User not found.", 404);  // Not Found
            }
            if (user.Role == "Admin")
            {
                return Result<string>.Failure("Admin cannot be deleted", 403);  // Forbidden
            }
            context.Users.Remove(user);

            await context.SaveChangesAsync();
            return Result<string>.Success(user.Id.ToString(), "User deleted successfully.", 200);  // OK
        }

        private string GenerateToken(int id, string name, string email, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["JWT:Issuer"],
                audience: configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
