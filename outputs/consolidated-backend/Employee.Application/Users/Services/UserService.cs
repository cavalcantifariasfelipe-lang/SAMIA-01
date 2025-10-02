using System.Linq;
using System.Threading.Tasks;
using Employee.Application.Common;
using Employee.Application.Users.Models;
using Employee.Domain.SeedWork;
using Employee.Domain.Users;
using Employee.Infra.Data.Users.Repository;

namespace Employee.Application.Users.Services
{
    public class UserService : BaseService, IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UserService(INotification notification, IUserRepository userRepository, IUnitOfWork unitOfWork) : base(notification)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<UserModelResponse> AddAsync(UserRequest userRequest) => await ExecuteAsync(async () =>
        {
            var user = User.Create(userRequest.Name, userRequest.Age);

            await _userRepository.InsertAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return user;
        });

        public async Task<UserModelResponse> GetAsync(int id) => await ExecuteAsync(async () =>
        {
            var user = await _userRepository.GetByIDAsync(id);
            if (user == null)
            {
                _notification.Add("Usuário não encontrado.");
            }
            return user;
        });

        public async Task<UserListResponse> GetAsync() => await ExecuteAsync(async () =>
        {
            var usuarios = _userRepository.GetAll().ToList();
            return usuarios;
        });

        public async Task<UserModelResponse> UpdateAsync(int id, UserRequest userRequest) => await ExecuteAsync(async () =>
        {
            var user = await _userRepository.GetByIDAsync(id);
            if (user == null)
            {
                _notification.Add("Usuário não encontrado.");
                return null;
            }

            user.Name = userRequest.Name;
            user.Age = userRequest.Age;

            await _userRepository.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();
            
            return user;
        });

        public async Task<BaseResponse> DeleteAsync(int id) => await ExecuteAsync(async () =>
        {
            var user = await _userRepository.GetByIDAsync(id);
            if (user == null)
            {
                _notification.Add("Usuário não encontrado.");
                return new BaseResponse { Sucesso = false, Mensagem = "Usuário não encontrado." };
            }

            await _userRepository.DeleteAsync(user);
            await _unitOfWork.SaveChangesAsync();
            
            return new BaseResponse { Sucesso = true, Mensagem = "Usuário excluído com sucesso." };
        });
    }
}
