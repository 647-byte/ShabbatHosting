using DTO.User;

namespace BLL.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserGetDto?> GetByIdAsync(int id);
        Task<List<UserGetDto>> GetAllAsync();
        Task<UserGetDto> CreateAsync(UserCreateDto dto);
        Task<UserGetDto?> UpdateAsync(UserUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}