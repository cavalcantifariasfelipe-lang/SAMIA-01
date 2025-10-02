using Microsoft.EntityFrameworkCore;
using Employee.Domain.Users;
using Employee.Domain.SeedWork;
using System.Threading;
using System.Threading.Tasks;

namespace Employee.Infra.Data
{
    public class ApplicationDbContext : DbContext, IUnitOfWork
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Usuarios { get; set; }

        public async Task SaveChangesAsync()
        {
            await base.SaveChangesAsync();
        }
    }
}
