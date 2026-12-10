using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Interfaces;
using ClinicaVet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVet.Infrastructure.Repositories
{
    public class TutorRepository : Repository<Tutor>, ITutorRepository
    {
        public TutorRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<List<Tutor>> ListarAsync()
        {
            return await _dbSet.AsNoTracking()
                .OrderBy(t => t.Nome)
                .ToListAsync();
        }

        public async Task<bool> PossuiAnimaisAsync(int tutorId)
        {
            return await _context.Animais.AnyAsync(a => a.TutorId == tutorId);
        }

        public async Task<bool> ExisteAsync(int id)
        {
            return await _dbSet.AnyAsync(t => t.Id == id);
        }
    }
}
