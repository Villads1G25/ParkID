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
    public class PuestoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PuestoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> SeedPuestos()
        {
            if (_context.Puestos.Any())
            {
                TempData["Mensaje"] = "Los puestos ya están creados.";
                return RedirectToAction(nameof(Index));
            }

            var nuevosPuestos = new List<Puesto>();

            for (int i = 1; i <= 50; i++)
            {
                nuevosPuestos.Add(new Puesto
                {
                    CodigoPuesto = $"A-{i:D2}",
                    Zona = "Zona A (Automóvil)",
                    TipoVehiculo = "Automóvil",
                    EstadoPuesto = "Disponible"
                });
            }

            for (int i = 1; i <= 25; i++)
            {
                nuevosPuestos.Add(new Puesto
                {
                    CodigoPuesto = $"B-{i:D2}",
                    Zona = "Zona B (Motocicleta)",
                    TipoVehiculo = "Motocicleta",
                    EstadoPuesto = "Disponible"
                });
            }

            for (int i = 1; i <= 25; i++)
            {
                nuevosPuestos.Add(new Puesto
                {
                    CodigoPuesto = $"C-{i:D2}",
                    Zona = "Zona C (Eco-Movilidad)",
                    TipoVehiculo = "Eco-Movilidad",
                    EstadoPuesto = "Disponible"
                });
            }

            _context.Puestos.AddRange(nuevosPuestos);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "¡Se han creado los 100 puestos con éxito!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Index()
        {
            var puestos = await _context.Puestos
                .OrderBy(p => p.Zona)
                .ThenBy(p => p.CodigoPuesto)
                .ToListAsync();
            return View(puestos);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var puesto = await _context.Puestos.FirstOrDefaultAsync(m => m.IdPuesto == id);
            return puesto == null ? NotFound() : View(puesto);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPuesto,CodigoPuesto,Zona,TipoVehiculo,EstadoPuesto")] Puesto puesto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(puesto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(puesto);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var puesto = await _context.Puestos.FindAsync(id);
            return puesto == null ? NotFound() : View(puesto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPuesto,CodigoPuesto,Zona,TipoVehiculo,EstadoPuesto")] Puesto puesto)
        {
            if (id != puesto.IdPuesto) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(puesto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Puestos.Any(e => e.IdPuesto == puesto.IdPuesto)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(puesto);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var puesto = await _context.Puestos.FirstOrDefaultAsync(m => m.IdPuesto == id);
            return View(puesto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var puesto = await _context.Puestos.FindAsync(id);
            if (puesto != null) _context.Puestos.Remove(puesto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}