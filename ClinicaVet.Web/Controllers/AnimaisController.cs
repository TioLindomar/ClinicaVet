using ClinicaVet.Application.Services;
using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicaVet.Web.Controllers
{
    public class AnimaisController : Controller
    {
        private readonly AnimalService _animalService;
        private readonly TutorService _tutorService;

        public AnimaisController(AnimalService animalService, TutorService tutorService)
        {
            _animalService = animalService;
            _tutorService = tutorService;
        }

        // GET: Animais
        public async Task<IActionResult> Index()
        {
            var animais = await _animalService.ListarAsync();
            return View(animais);
        }

        // GET: Animais/Create
        public async Task<IActionResult> Create()
        {
            await CarregarTutores();
            return View(new Animal { DataNascimento = DateTime.Today });
        }

        // POST: Animais/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Especie,DataNascimento,Peso,TutorId")] Animal animal)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _animalService.CriarAsync(animal);
                    TempData["Sucesso"] = "Animal cadastrado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (RegraNegocioException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarTutores(animal.TutorId);
            return View(animal);
        }

        // GET: Animais/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var animal = await _animalService.ObterAsync(id.Value);
            if (animal == null)
                return NotFound();

            await CarregarTutores(animal.TutorId);
            return View(animal);
        }

        // POST: Animais/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Especie,DataNascimento,Peso,TutorId")] Animal animal)
        {
            if (id != animal.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _animalService.AtualizarAsync(id, animal);
                    TempData["Sucesso"] = "Animal atualizado.";
                    return RedirectToAction(nameof(Index));
                }
                catch (NaoEncontradoException)
                {
                    return NotFound();
                }
                catch (RegraNegocioException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await CarregarTutores(animal.TutorId);
            return View(animal);
        }

        // GET: Animais/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var animal = await _animalService.ObterAsync(id.Value);
            if (animal == null)
                return NotFound();

            return View(animal);
        }

        // POST: Animais/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _animalService.ExcluirAsync(id);
                TempData["Sucesso"] = "Animal excluído.";
            }
            catch (NaoEncontradoException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // monta o <select> de tutores
        private async Task CarregarTutores(int? tutorSelecionado = null)
        {
            var tutores = await _tutorService.ListarAsync();
            ViewBag.TutorId = new SelectList(tutores, "Id", "Nome", tutorSelecionado);
        }
    }
}
