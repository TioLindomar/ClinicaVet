using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Domain.Interfaces;

namespace ClinicaVet.Application.Services
{
    public class TutorService
    {
        private readonly ITutorRepository _tutorRepository;

        public TutorService(ITutorRepository tutorRepository)
        {
            _tutorRepository = tutorRepository;
        }

        public async Task<List<Tutor>> ListarAsync()
        {
            return await _tutorRepository.ListarAsync();
        }

        public async Task<Tutor?> ObterAsync(int id)
        {
            return await _tutorRepository.ObterPorIdAsync(id);
        }

        public async Task<Tutor> CriarAsync(Tutor tutor)
        {
            Validar(tutor);

            tutor.Nome = tutor.Nome.Trim();
            tutor.DataCadastro = DateTime.UtcNow;

            await _tutorRepository.AdicionarAsync(tutor);
            return tutor;
        }

        public async Task AtualizarAsync(int id, Tutor dados)
        {
            var tutor = await _tutorRepository.ObterPorIdAsync(id);
            if (tutor == null)
                throw new NaoEncontradoException("Tutor não encontrado.");

            Validar(dados);

            tutor.Nome = dados.Nome.Trim();
            tutor.Telefone = dados.Telefone;
            tutor.Email = dados.Email;
            // DataCadastro não muda na edição

            await _tutorRepository.AtualizarAsync(tutor);
        }

        public async Task ExcluirAsync(int id)
        {
            var tutor = await _tutorRepository.ObterPorIdAsync(id);
            if (tutor == null)
                throw new NaoEncontradoException("Tutor não encontrado.");

            // Regra: não pode excluir tutor que ainda tem animal cadastrado
            if (await _tutorRepository.PossuiAnimaisAsync(id))
                throw new RegraNegocioException("Não é possível excluir este tutor porque existem animais vinculados a ele. Exclua ou transfira os animais primeiro.");

            await _tutorRepository.RemoverAsync(tutor);
        }

        private static void Validar(Tutor tutor)
        {
            if (string.IsNullOrWhiteSpace(tutor.Nome))
                throw new RegraNegocioException("O nome do tutor é obrigatório.");

            // telefone tem que ter pelo menos DDD + 8 dígitos
            var digitos = new string((tutor.Telefone ?? "").Where(char.IsDigit).ToArray());
            if (digitos.Length < 10 || digitos.Length > 11)
                throw new RegraNegocioException("Telefone inválido. Informe com DDD, ex: (34) 99999-9999.");
        }
    }
}
