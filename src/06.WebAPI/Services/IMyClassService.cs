using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public interface IMyClassService
    {
        Task<List<MyClassDto>> GetMyClassesAsync(int userId);
    }
}
