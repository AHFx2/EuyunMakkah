using System.Linq.Expressions;
using EuyunMakkah.Data.EntityFrameworkCore.Context;
using Microsoft.EntityFrameworkCore;

namespace EuyunMakkah.Data.Repositroies
{
    public class Repository<TEntity> where TEntity : class
    {
        private readonly AppDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        public async Task AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
        public async Task UpdateAsync(TEntity entity)
        {
            await Task.Run(() => _dbSet.Update(entity));
        }
    }
}
