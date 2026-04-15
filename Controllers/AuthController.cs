using CreativeIdeasApp.Data;
using CreativeIdeasApp.Models;
using CreativeIdeasApp.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CreativeIdeasApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;
        private const string ProfesorUser = "profesor";
        private const string ProfesorPass = "profesor123";

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        // ─── REGISTER ───────────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Verificar que el nombre no esté en uso
            bool nombreEnUso = await _db.Teams.AnyAsync(t =>
                t.NombreEquipo.ToLower() == model.NombreEquipo.ToLower());

            if (nombreEnUso)
            {
                ModelState.AddModelError("NombreEquipo",
                    "Ya hay un equipo con ese nombre, ingrese otro nombre.");
                return View(model);
            }

            Team equipo = new Team
            {
                NombreEquipo = model.NombreEquipo,
                PasswordHash = HashPassword(model.Password),
                CantidadIntegrantes = model.CantidadIntegrantes,
                NombresIntegrantes = model.NombresIntegrantes
            };

            _db.Teams.Add(equipo);
            await _db.SaveChangesAsync();

            TempData["Success"] = "¡Ingresado con éxito! Ahora podés iniciar sesión.";
            return RedirectToAction("Login");
        }

        // ─── LOGIN ───────────────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Verificar si es el profesor
            if (model.NombreEquipo == ProfesorUser && model.Password == ProfesorPass)
            {
                await SignInAsync(model.NombreEquipo, "Profesor", 0);
                return RedirectToAction("Index", "Professor");
            }

            // Verificar si es un equipo alumno
            Team? equipo = await _db.Teams.FirstOrDefaultAsync(t =>
                t.NombreEquipo.ToLower() == model.NombreEquipo.ToLower());

            if (equipo == null || equipo.PasswordHash != HashPassword(model.Password))
            {
                ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
                return View(model);
            }

            await SignInAsync(equipo.NombreEquipo, "Equipo", equipo.Id);
            return RedirectToAction("Index", "Student");
        }

        // ─── LOGOUT ──────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // ─── Helpers ─────────────────────────────────────────────────────────────
        private async Task SignInAsync(string nombre, string rol, int teamId)
        {
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, nombre),
                new Claim(ClaimTypes.Role, rol),
                new Claim("TeamId", teamId.ToString())
            };

            ClaimsIdentity identity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            AuthenticationProperties props = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(4)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                props);
        }

        private static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}
