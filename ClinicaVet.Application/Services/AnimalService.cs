using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Domain.Interfaces;

namespace ClinicaVet.Application.Services
{
    public class AnimalService
    {
        private const decimal PesoMaximo = 1000m;

        private readonly IAnimalRepository _animalRepository;
        private readonly ITutorRepository _tutorRepository;

        public AnimalService(IAnimalRepository animalRepository, ITutorRepository tutorRepository)
        {
            _animalRepository = animalRepository;
            _tutorRepository = tutorRepository;
        }

        public async Task<List<Animal>> ListarAsync()
        {
            return await _animalRepository.ListarComTutorAsync();
        }

        public async Task<Animal?> ObterAsync(int id)
        {
            return await _animalRepository.ObterComTutorAsync(id);
        }

        public async Task<Animal> CriarAsync(Animal animal)
        {
            await ValidarAsync(animal);

            animal.Nome = animal.Nome.Trim();
            animal.DataNascimento = animal.DataNascimento.Date;

            await _animalRepository.AdicionarAsync(animal);
            return animal;
        }

        public async Task AtualizarAsync(int id, Animal dados)
        {
            var animal = await _animalRepository.ObterPorIdAsync(id);
            if (animal == null)
                throw new NaoEncontradoException("Animal não encontrado.");

            await ValidarAsync(dados);

            animal.Nome = dados.Nome.Trim();
            animal.Especie = dados.Especie;
            animal.DataNascimento = dados.DataNascimento.Date;
            animal.Peso = dados.Peso;
            animal.TutorId = dados.TutorId;

            await _animalRepository.AtualizarAsync(animal);
        }

        public async Task ExcluirAsync(int id)
        {
            var animal = await _animalRepository.ObterPorIdAsync(id);
            if (animal == null)
                throw new NaoEncontradoException("Animal não encontrado.");

            await _animalRepository.RemoverAsync(animal);
        }

        private async Task ValidarAsync(Animal animal)
        {
            if (string.IsNullOrWhiteSpace(animal.Nome))
                throw new RegraNegocioException("O nome do animal é obrigatório.");

            // Regra: data de nascimento não pode ser no futuro
            if (animal.DataNascimento.Date > DateTime.Today)
                throw new RegraNegocioException("A data de nascimento não pode ser uma data futura.");

            if (animal.DataNascimento.Year < 1950)
                throw new RegraNegocioException("Data de nascimento inválida.");

            // Regra: peso tem que ser positivo e dentro de um limite
            if (animal.Peso <= 0)
                throw new RegraNegocioException("O peso deve ser maior que zero.");

            if (animal.Peso > PesoMaximo)
                throw new RegraNegocioException($"O peso não pode passar de {PesoMaximo} kg.");

            if (!await _tutorRepository.ExisteAsync(animal.TutorId))
                throw new RegraNegocioException("O tutor informado não existe.");
        }
    }
}
