using CreativeIdeasApp.Data;
using CreativeIdeasApp.Models;
using CreativeIdeasApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CreativeIdeasApp.Controllers
{
    [Authorize(Roles = "Equipo")]
    public class StudentController : Controller
    {
        private readonly AppDbContext _db;

        public StudentController(AppDbContext db)
        {
            _db = db;
        }

        private int GetTeamId()
        {
            string? raw = User.FindFirstValue("TeamId");
            return int.TryParse(raw, out int id) ? id : 0;
        }

        // ─── Panel principal del equipo ──────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int teamId = GetTeamId();
            Team? equipo = await _db.Teams
                .Include(t => t.Ideas)
                .FirstOrDefaultAsync(t => t.Id == teamId);

            return View(equipo);
        }

        // ─── Postular / editar idea ──────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> PostIdea()
        {
            int teamId = GetTeamId();
            // Si ya tienen ideas, mostramos la última para que puedan modificar
            Idea? ideaExistente = await _db.Ideas
                .Where(i => i.TeamId == teamId)
                .OrderByDescending(i => i.FechaPostulacion)
                .FirstOrDefaultAsync();

            PostIdeaViewModel vm = new PostIdeaViewModel
            {
                Texto = ideaExistente?.Texto ?? string.Empty
            };

            ViewBag.IdeaExistenteId = ideaExistente?.Id;
            ViewBag.IdeaAprobada = ideaExistente?.Aprobada ?? false;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostIdea(PostIdeaViewModel model, int? ideaExistenteId)
        {
            if (!ModelState.IsValid)
                return View(model);

            int teamId = GetTeamId();

            if (ideaExistenteId.HasValue)
            {
                // Editar idea existente (solo si no está aprobada)
                Idea? ideaDB = await _db.Ideas.FindAsync(ideaExistenteId.Value);
                if (ideaDB != null && ideaDB.TeamId == teamId)
                {
                    if (ideaDB.Aprobada)
                    {
                        TempData["Error"] = "Tu idea ya fue aprobada y no puede modificarse.";
                        return RedirectToAction("Index");
                    }

                    ideaDB.Texto = model.Texto;
                    ideaDB.FechaPostulacion = DateTime.Now;
                    ideaDB.EsCreativa = false;
                    ideaDB.EstaBienPlanteada = false;
                    ideaDB.Aprobada = false;
                    await _db.SaveChangesAsync();

                    TempData["Success"] = "La idea fue actualizada con éxito, espere por aprobación.";
                    return RedirectToAction("Index");
                }
            }

            // Nueva idea
            Idea nuevaIdea = new Idea
            {
                Texto = model.Texto,
                FechaPostulacion = DateTime.Now,
                TeamId = teamId
            };

            _db.Ideas.Add(nuevaIdea);
            await _db.SaveChangesAsync();

            TempData["Success"] = "La idea fue postulada con éxito, espere por aprobación.";
            return RedirectToAction("Index");
        }
    }
}
