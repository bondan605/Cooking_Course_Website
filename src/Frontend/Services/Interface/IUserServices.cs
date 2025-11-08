using Frontend.Models;

namespace Frontend.Services.Interface
{
    public interface IUserService
    {
        Task<PagedResponse<IEnumerable<UserModel>>> GetAllUsersAsync(
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "id",
            string sortDirection = "asc",
            string? search = null);

        Task<ApiResponse<UserModel>> GetUserByIdAsync(int id);
        Task<ApiResponse<UserModel>> CreateUserAsync(UserCreateModel model);
        Task<ApiResponse<UserModel>> UpdateUserAsync(int id, UserUpdateModel model);
        Task<ApiResponse<bool>> DeleteUserAsync(int id);
    }
}
