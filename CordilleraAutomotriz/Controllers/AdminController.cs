using CordilleraAutomotriz.Data;
using CordilleraAutomotriz.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CordilleraAutomotriz.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _userManager.Users
                .OrderBy(usuario => usuario.Email)
                .ToListAsync();

            var lista = new List<AdminUserViewModel>();

            foreach (var usuario in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(usuario);

                lista.Add(new AdminUserViewModel
                {
                    Id = usuario.Id,
                    NombreCompleto = usuario.NombreCompleto,
                    Email = usuario.Email ?? "",
                    Telefono = usuario.PhoneNumber ?? "",
                    Rol = string.Join(", ", roles),
                    Deshabilitada = usuario.LockoutEnd.HasValue &&
                        usuario.LockoutEnd.Value > DateTimeOffset.UtcNow
                });
            }

            return View(lista);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarRol(string id, string rol)
        {
            if (rol != "Cliente" && rol != "Administrador")
                return BadRequest();

            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
                return NotFound();

            var rolesActuales = await _userManager.GetRolesAsync(usuario);
            var deshabilitado = usuario.LockoutEnd.HasValue &&
                usuario.LockoutEnd.Value > DateTimeOffset.UtcNow;

            if (rolesActuales.Contains("Administrador") &&
                rol == "Cliente" &&
                !deshabilitado &&
                await ContarAdminsActivosAsync() <= 1)
            {
                TempData["MensajeAdmin"] =
                    "No se puede quitar el rol al último Administrador activo.";
                return RedirectToAction(nameof(Index));
            }

            if (!rolesActuales.Contains(rol))
            {
                var agregar = await _userManager.AddToRoleAsync(usuario, rol);
                if (!agregar.Succeeded)
                {
                    TempData["MensajeAdmin"] = "No se pudo asignar el rol.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var rolesAQuitar = rolesActuales.Where(actual => actual != rol).ToList();
            if (rolesAQuitar.Count > 0)
            {
                var quitar = await _userManager.RemoveFromRolesAsync(usuario, rolesAQuitar);
                if (!quitar.Succeeded)
                {
                    TempData["MensajeAdmin"] = "No se pudo quitar el rol anterior.";
                    return RedirectToAction(nameof(Index));
                }
            }

            TempData["MensajeAdmin"] = "Rol actualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(string id, bool habilitar)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
                return NotFound();

            if (!habilitar && _userManager.GetUserId(User) == usuario.Id)
            {
                TempData["MensajeAdmin"] = "No puedes deshabilitar tu propia cuenta.";
                return RedirectToAction(nameof(Index));
            }

            var roles = await _userManager.GetRolesAsync(usuario);
            var estaActivo = !usuario.LockoutEnd.HasValue ||
                usuario.LockoutEnd.Value <= DateTimeOffset.UtcNow;

            if (!habilitar &&
                estaActivo &&
                roles.Contains("Administrador") &&
                await ContarAdminsActivosAsync() <= 1)
            {
                TempData["MensajeAdmin"] =
                    "No se puede deshabilitar al último Administrador activo.";
                return RedirectToAction(nameof(Index));
            }

            var activarBloqueo = await _userManager.SetLockoutEnabledAsync(usuario, true);
            if (!activarBloqueo.Succeeded)
            {
                TempData["MensajeAdmin"] = "No se pudo actualizar la cuenta.";
                return RedirectToAction(nameof(Index));
            }

            DateTimeOffset? fechaBloqueo =
                habilitar ? null : DateTimeOffset.MaxValue;

            var resultado =
                await _userManager.SetLockoutEndDateAsync(usuario, fechaBloqueo);

            TempData["MensajeAdmin"] = resultado.Succeeded
                ? (habilitar ? "Cuenta habilitada." : "Cuenta deshabilitada.")
                : "No se pudo actualizar el estado de la cuenta.";

            return RedirectToAction(nameof(Index));
        }

        private async Task<int> ContarAdminsActivosAsync()
        {
            var administradores =
                await _userManager.GetUsersInRoleAsync("Administrador");

            return administradores.Count(usuario =>
                !usuario.LockoutEnd.HasValue ||
                usuario.LockoutEnd.Value <= DateTimeOffset.UtcNow);
        }
    }
}
