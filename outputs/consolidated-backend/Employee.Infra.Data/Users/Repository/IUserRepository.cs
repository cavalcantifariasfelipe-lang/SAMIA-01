using Employee.Domain;
using Employee.Domain.Users;

namespace Employee.Infra.Data.Users.Repository
{
    public interface IUserRepository : IBaseRepository<User>
    {
    }
}
