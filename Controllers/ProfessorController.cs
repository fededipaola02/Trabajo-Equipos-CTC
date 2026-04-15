using CreativeIdeasApp.Data;
using CreativeIdeasApp.Models;
using CreativeIdeasApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CreativeIdeasApp.Controllers
{
    [Authorize(Roles = "Profesor")]
    public class ProfessorController : Controller
    {
        private readonly AppDbContext _db;

        public ProfessorController(AppDbContext db)
        {
            _db = db;
        }

        // ─── Listado de ideas ordenadas por fecha ────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Idea> ideas = await _db.Ideas
                .Include(i => i.Team)
                .OrderByDescending(i => i.FechaPostulacion)
                .ToListAsync();

            return View(ideas);
        }

        // ─── Detalle + validación de una idea ───────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Validate(int id)
        {
            Idea? idea = await _db.Ideas
                .Include(i => i.Team)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (idea == null) return NotFound();

            ValidateIdeaViewModel vm = new ValidateIdeaViewModel
            {
                IdeaId      = idea.Id,
                EsCreativa  = idea.EsCreativa,
                EstaBienPlanteada = idea.EstaBienPlanteada,
                Aprobada    = idea.Aprobada
            };

            ViewBag.Idea = idea;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Validate(ValidateIdeaViewModel model)
        {
            Idea? idea = await _db.Ideas
                .Include(i => i.Team)
                .FirstOrDefaultAsync(i => i.Id == model.IdeaId);

            if (idea == null) return NotFound();

            idea.EsCreativa        = model.EsCreativa;
            idea.EstaBienPlanteada = model.EstaBienPlanteada;
            idea.Aprobada          = model.Aprobada;

            await _db.SaveChangesAsync();

            string mensaje = model.Aprobada ? "✅ Idea aprobada." : "💾 Cambios guardados.";
            TempData["Success"] = mensaje;
            return RedirectToAction("Index");
        }
    }
}
