using ClinicaVet.Domain.Interfaces;
using ClinicaVet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVet.Infrastructure.Repositories
{
    // repositório genérico, os específicos herdam daqui
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<List<T>> ListarAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public virtual async Task<T?> ObterPorIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AdicionarAsync(T entidade)
        {
            _dbSet.Add(entidade);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(T entidade)
        {
            _dbSet.Update(entidade);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(T entidade)
        {
            _dbSet.Remove(entidade);
            await _context.SaveChangesAsync();
        }
    }
}
