using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkID.Data;
using ParkID.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkID.Controllers
{
    [Authorize]
    public class EmpresasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmpresasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Empresas
        public async Task<IActionResult> Index()
        {
            // REPLICA DE VEHÍCULO: Admin ve todas, Usuario solo las suyas
            if (User.IsInRole("Admin"))
            {
                return View(await _context.Empresas.ToListAsync());
            }

            var emailUsuario = User.Identity.Name;
            return View(await _context.Empresas
                .Where(e => e.UsuarioLogueado == emailUsuario)
                .ToListAsync());
        }

        // GET: Empresas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var empresa = await _context.Empresas.FirstOrDefaultAsync(m => m.IdEmpresa == id);
            if (empresa == null) return NotFound();

            // Seguridad: Solo Admin o Dueño
            if (!User.IsInRole("Admin") && empresa.UsuarioLogueado != User.Identity.Name) return Forbid();

            return View(empresa);
        }

        // GET: Empresas/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Empresas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("NombreEmpresa,NIT")] Empresa empresa)
        {
            // 1. Asignación automática del dueño (Igual que en Vehículos)
            var nombreUsuario = User.Identity.Name;
            empresa.UsuarioLogueado = nombreUsuario;

            // 2. REPLICA TÉCNICA CLAVE: 
            // Limpiamos errores de "campo requerido" que vienen de la vista
            ModelState.ClearValidationState(nameof(Empresa));

            // 3. Volvemos a validar ahora que el objeto ya tiene el UsuarioLogueado
            if (TryValidateModel(empresa))
            {
                _context.Add(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Si falla algo (ej. campos vacíos), vuelve a la vista con los errores
            return View(empresa);
        }

        // GET: Empresas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null) return NotFound();

            // Solo Admin o Dueño
            if (!User.IsInRole("Admin") && empresa.UsuarioLogueado != User.Identity.Name) return Forbid();

            return View(empresa);
        }

        // POST: Empresas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdEmpresa,NombreEmpresa,NIT,UsuarioLogueado")] Empresa empresa)
        {
            if (id != empresa.IdEmpresa) return NotFound();

            // Limpieza de validación para edición
            ModelState.ClearValidationState(nameof(Empresa));

            if (TryValidateModel(empresa))
            {
                try
                {
                    _context.Update(empresa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmpresaExists(empresa.IdEmpresa)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(empresa);
        }

        // GET: Empresas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || !User.IsInRole("Admin")) return NotFound();

            var empresa = await _context.Empresas.FirstOrDefaultAsync(m => m.IdEmpresa == id);
            if (empresa == null) return NotFound();

            return View(empresa);
        }

        // POST: Empresas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!User.IsInRole("Admin")) return Forbid();

            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa != null)
            {
                _context.Empresas.Remove(empresa);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EmpresaExists(int id)
        {
            return _context.Empresas.Any(e => e.IdEmpresa == id);
        }
    }
}