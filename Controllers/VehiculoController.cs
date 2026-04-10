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
    public class VehiculoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VehiculoController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GenerarCodigoUnico()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            string codigo;

            do
            {
                codigo = new string(Enumerable.Repeat(chars, 6)
                    .Select(s => s[random.Next(s.Length)]).ToArray());
            }
            while (_context.Vehiculos.Any(v => v.Placa == codigo));

            return codigo;
        }

        public async Task<IActionResult> Index()
        {
            var nombreUsuario = User.Identity.Name;

            if (User.IsInRole("Admin"))
                return View(await _context.Vehiculos.ToListAsync());

            return View(await _context.Vehiculos
                .Where(v => v.UsuarioLogueado == nombreUsuario)
                .ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Placa,TipoVehiculo")] Vehiculo vehiculo)
        {
            var nombreUsuario = User.Identity.Name;

            // ===============================
            // 🔴 VALIDACIÓN 1: Límite por usuario
            // ===============================
            if (!User.IsInRole("Admin"))
            {
                var conteoUsuario = await _context.Vehiculos
                    .CountAsync(v => v.UsuarioLogueado == nombreUsuario && v.TipoVehiculo == vehiculo.TipoVehiculo);

                if (conteoUsuario >= 2)
                {
                    ModelState.AddModelError(string.Empty, "Ya tienes el límite de 2 vehículos de este tipo.");
                    return View(vehiculo);
                }
            }

            // ===============================
            // 🔥 NORMALIZAR TIPO
            // ===============================
            string tipo = vehiculo.TipoVehiculo?.Trim();

            string tipoNormalizado = tipo switch
            {
                "Bicicleta" or "MotoElectrica" or "Scooter" => "Eco-Movilidad",
                _ => tipo
            };

            // ===============================
            // 🔥 VALIDACIÓN 2: CAPACIDAD
            // ===============================
            var totalPuestos = await _context.Puestos
                .CountAsync(p => p.TipoVehiculo == tipoNormalizado);

            var totalVehiculos = await _context.Vehiculos
                .CountAsync(v => v.TipoVehiculo == vehiculo.TipoVehiculo);

            if (totalVehiculos >= totalPuestos)
            {
                ModelState.AddModelError(string.Empty, $"No hay cupos disponibles para {vehiculo.TipoVehiculo}.");
                return View(vehiculo);
            }
                     
            // ===============================
            // 🧾 DATOS EXTRA
            // ===============================
            vehiculo.UsuarioLogueado = nombreUsuario;
            vehiculo.IdCliente = 1;

            ModelState.ClearValidationState(nameof(Vehiculo));

            if (TryValidateModel(vehiculo))
            {
                _context.Add(vehiculo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(vehiculo);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(m => m.IdVehiculo == id);

            if (vehiculo == null) return NotFound();

            return View(vehiculo);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || !User.IsInRole("Admin")) return NotFound();

            var vehiculo = await _context.Vehiculos.FindAsync(id);
            return View(vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Vehiculo vehiculo)
        {
            if (id != vehiculo.IdVehiculo || !User.IsInRole("Admin"))
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(vehiculo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(vehiculo);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || !User.IsInRole("Admin")) return NotFound();

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(m => m.IdVehiculo == id);

            return View(vehiculo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!User.IsInRole("Admin")) return Forbid();

            var vehiculo = await _context.Vehiculos.FindAsync(id);

            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
