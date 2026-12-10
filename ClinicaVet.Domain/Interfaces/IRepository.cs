namespace ClinicaVet.Domain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> ListarAsync();
        Task<T?> ObterPorIdAsync(int id);
        Task AdicionarAsync(T entidade);
        Task AtualizarAsync(T entidade);
        Task RemoverAsync(T entidade);
    }
}
