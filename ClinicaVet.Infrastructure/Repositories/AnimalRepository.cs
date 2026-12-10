using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Interfaces;
using ClinicaVet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVet.Infrastructure.Repositories
{
    public class AnimalRepository : Repository<Animal>, IAnimalRepository
    {
        public AnimalRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Animal>> ListarComTutorAsync()
        {
            return await _dbSet
                .Include(a => a.Tutor)
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync();
        }

        public async Task<Animal?> ObterComTutorAsync(int id)
        {
            return await _dbSet
                .Include(a => a.Tutor)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
