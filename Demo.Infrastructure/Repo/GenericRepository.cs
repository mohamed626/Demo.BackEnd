using Demo.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Demo.Infrastructure.Repo
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly DemoDBContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(DemoDBContext demoDBContext)
        {
            _context = demoDBContext;
            _dbSet = demoDBContext.Set<T>();

        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync(
           params Expression<Func<T, object>>[] includeProperties)
        {
            IQueryable<T> query = _dbSet; // start query from DbSet

            if (includeProperties != null)
            {
                foreach (var include in includeProperties)
                {
                    query = query.Include(include); // apply each include
                }
            }

            return await query.ToListAsync(); // execute query
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
            _context.SaveChanges();
        }

        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
            _context.SaveChanges();
        }
    }
}
