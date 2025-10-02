using System.Threading.Tasks;
using Employee.Application.Users.Models;
using Employee.Application.Common;

namespace Employee.Application.Users.Services
{
    public interface IUserService
    {
        Task<UserListResponse> GetAsync();
        Task<UserModelResponse> GetAsync(int id);
        Task<UserModelResponse> AddAsync(UserRequest userRequest);
        Task<UserModelResponse> UpdateAsync(int id, UserRequest userRequest);
        Task<BaseResponse> DeleteAsync(int id);
    }
}
