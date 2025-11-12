using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;
using System.Linq.Expressions;

namespace PharmacyApp.Repositories
{
  
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _ctx;
        public Repository(AppDbContext ctx) { _ctx = ctx; }

        public async Task AddAsync(T entity) => await _ctx.Set<T>().AddAsync(entity);
        public async Task<T?> GetAsync(int id) => await _ctx.Set<T>().FindAsync(id);
        public async Task<IEnumerable<T>> GetAllAsync() => await _ctx.Set<T>().ToListAsync();
        public void Remove(T entity) => _ctx.Set<T>().Remove(entity);
        public void Update(T entity) => _ctx.Set<T>().Update(entity);
        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
            await _ctx.Set<T>().Where(predicate).ToListAsync();
    }
}
