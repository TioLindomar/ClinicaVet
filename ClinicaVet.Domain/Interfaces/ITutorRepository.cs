using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Domain.Interfaces
{
    public interface ITutorRepository : IRepository<Tutor>
    {
        Task<bool> PossuiAnimaisAsync(int tutorId);
        Task<bool> ExisteAsync(int id);
    }
}
