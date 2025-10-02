using System.Threading.Tasks;

namespace Employee.Domain.SeedWork
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync();
    }
}
