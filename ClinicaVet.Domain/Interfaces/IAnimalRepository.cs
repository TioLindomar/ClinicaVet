using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Domain.Interfaces
{
    public interface IAnimalRepository : IRepository<Animal>
    {
        // traz o animal junto com o tutor (Include)
        Task<List<Animal>> ListarComTutorAsync();
        Task<Animal?> ObterComTutorAsync(int id);
    }
}
