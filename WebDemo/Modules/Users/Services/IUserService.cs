using WebDemo.Modules.Users.DTOs;

namespace WebDemo.Modules.Users.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseDto>> GetAllUserAsync();
        Task<UserResponseDto> GetUserByIdAsync(int id);
        Task<UserResponseDto> CreateUserAsync(CreateUserDto newUser);
        Task<UserResponseDto> UpdateUserAsync(int id, UpdateUserDto user);
        Task<UserResponseDto> PatrialUpdateUserAsync(int id, PatchUserDto user);
        Task<bool> DeleteUserAsync(int id);
    }
}
