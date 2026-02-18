using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using WebDemo.Modules.Users.DTOs;
using WebDemo.Shared.Database;
using WebDemo.Modules.Users.Models;

namespace WebDemo.Modules.Users.Services
{
    public class UserService: IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUserAsync()
        {
            var users = await _context.Users.Where(u => u.IsActive).OrderByDescending(u => u.CreatedAt).ToListAsync();

            return users.Select(u => MapToResponseDto(u));
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsActive);

            return user == null ? null : MapToResponseDto(user);
        }

        public async Task<UserResponseDto> CreateUserAsync(CreateUserDto newUser)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == newUser.Email);

            if (existingUser is not null) throw new InvalidOperationException("A user with this email already exist");

            var user = new User
            {
                Email = newUser.Email,
                FirstName = newUser.FirtName,
                LastName = newUser.LastName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return MapToResponseDto(user);
        }

        public async Task<UserResponseDto?> PatrialUpdateUserAsync(int id, PatchUserDto newData)
        {
            var user = await _context.Users.FindAsync(id);

            if (user is null) throw new InvalidOperationException("User doesn't exist");

            if (!string.IsNullOrEmpty(newData.FirstName)) user.FirstName = newData.FirstName;
            if (!string.IsNullOrEmpty(newData.LastName)) user.LastName = newData.LastName;
            if (newData.IsActive.HasValue) user.IsActive = newData.IsActive.Value;

            await _context.SaveChangesAsync();

            return MapToResponseDto(user);
        }

        public async Task<UserResponseDto> UpdateUserAsync(int id, UpdateUserDto newUserData)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser is null || !existingUser.IsActive) throw new InvalidOperationException("User doesn't exist");

            existingUser.FirstName = newUserData.FirstName;
            existingUser.LastName = newUserData.LastName;
            existingUser.IsActive = newUserData.IsActive;

            await _context.SaveChangesAsync();

            return MapToResponseDto(existingUser);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user is null) throw new InvalidOperationException("User doesn't exist");

            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        private static UserResponseDto MapToResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsActive = user.IsActive
            };
        }
    }
}
