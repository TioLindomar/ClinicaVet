using ClinicaVet.Application.Services;
using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVet.Web.Controllers
{
    public class TutoresController : Controller
    {
        private readonly TutorService _tutorService;

        public TutoresController(TutorService tutorService)
        {
            _tutorService = tutorService;
        }

        // GET: Tutores
        public async Task<IActionResult> Index()
        {
            var tutores = await _tutorService.ListarAsync();
            return View(tutores);
        }

        // GET: Tutores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tutores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Telefone,Email")] Tutor tutor)
        {
            if (!ModelState.IsValid)
                return View(tutor);

            try
            {
                await _tutorService.CriarAsync(tutor);
                TempData["Sucesso"] = "Tutor cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(tutor);
            }
        }

        // GET: Tutores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var tutor = await _tutorService.ObterAsync(id.Value);
            if (tutor == null)
                return NotFound();

            return View(tutor);
        }

        // POST: Tutores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Telefone,Email")] Tutor tutor)
        {
            if (id != tutor.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(tutor);

            try
            {
                await _tutorService.AtualizarAsync(id, tutor);
                TempData["Sucesso"] = "Tutor atualizado.";
                return RedirectToAction(nameof(Index));
            }
            catch (NaoEncontradoException)
            {
                return NotFound();
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(tutor);
            }
        }

        // GET: Tutores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var tutor = await _tutorService.ObterAsync(id.Value);
            if (tutor == null)
                return NotFound();

            return View(tutor);
        }

        // POST: Tutores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _tutorService.ExcluirAsync(id);
                TempData["Sucesso"] = "Tutor excluído.";
            }
            catch (NaoEncontradoException)
            {
                return NotFound();
            }
            catch (RegraNegocioException ex)
            {
                // tutor com animal vinculado cai aqui
                TempData["Erro"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
