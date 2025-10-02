using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Employee.Domain;
using Employee.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Employee.Infra.Data.Users.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<User> _dbSet;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<User>();
        }

        public IQueryable<User> GetAll()
        {
            return _dbSet;
        }

        public IQueryable<User> Get(Expression<Func<User, bool>> expression)
        {
            return _dbSet.Where(expression);
        }

        public async Task<User?> GetByIDAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task InsertAsync(User entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task DeleteAsync(object id)
        {
            var entity = await GetByIDAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        public Task DeleteAsync(User entity)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(User entity)
        {
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }
    }
}
