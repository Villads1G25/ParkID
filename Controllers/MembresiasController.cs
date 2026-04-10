using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ParkID.Data;
using ParkID.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ParkID1.Controllers
{
    [Authorize]
    public class MembresiasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MembresiasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===================== INDEX =====================
        public async Task<IActionResult> Index()
        {
            var usuario = User.Identity?.Name;
            var query = _context.Membresias.Include(m => m.Tarifa).AsQueryable();

            if (usuario != "admin@parqueadero.com" && !User.IsInRole("Admin"))
            {
                query = query.Where(m => m.UsuarioLogueado == usuario);
            }

            return View(await query.ToListAsync());
        }

        // ===================== DETAILS =====================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var membresia = await _context.Membresias
                .Include(m => m.Tarifa)
                .FirstOrDefaultAsync(m => m.IdMembresia == id);

            if (membresia == null) return NotFound();

            return View(membresia);
        }

        // ===================== CREATE =====================
        public async Task<IActionResult> Create()
        {
            var usuario = User.Identity?.Name;

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Correo == usuario);

            if (cliente == null)
                return RedirectToAction("Index", "Home");

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v =>
                    v.IdCliente == cliente.IdCliente ||
                    v.UsuarioLogueado == usuario);

            if (vehiculo == null)
                return RedirectToAction("Index", "Home");

            var tarifas = await _context.Tarifas
                .Where(t => t.TipoVehiculo.ToLower() == vehiculo.TipoVehiculo.ToLower())
                .Select(t => new
                {
                    t.IdTarifa,
                    Texto = $"{t.TipoVehiculo} - {t.TipoMembresia} (${t.Valor})"
                })
                .ToListAsync();

            ViewData["IdTarifa"] = new SelectList(tarifas, "IdTarifa", "Texto");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Membresia membresia)
        {
            return RedirectToAction("SimuladorPago", new
            {
                idTarifa = membresia.IdTarifa,
                f1 = membresia.FechaInicio.ToString("yyyy-MM-dd"),
                f2 = membresia.FechaFin.ToString("yyyy-MM-dd")
            });
        }

        // ===================== RENOVAR =====================
        public async Task<IActionResult> Renovar()
        {
            var usuario = User.Identity?.Name;

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Correo == usuario);

            if (cliente == null)
                return RedirectToAction("Index", "Home");

            var membresiaActual = await _context.Membresias
                .Where(m => m.IdCliente == cliente.IdCliente)
                .OrderByDescending(m => m.FechaFin)
                .FirstOrDefaultAsync();

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v => v.IdCliente == cliente.IdCliente);

            if (vehiculo == null)
                return RedirectToAction("Index", "Home");

            var tarifas = await _context.Tarifas
                .Where(t => t.TipoVehiculo == vehiculo.TipoVehiculo)
                .Select(t => new
                {
                    t.IdTarifa,
                    Texto = $"{t.TipoMembresia} (${t.Valor})"
                })
                .ToListAsync();

            ViewData["IdTarifa"] = new SelectList(tarifas, "IdTarifa", "Texto", membresiaActual?.IdTarifa);

            var sugerencia = (membresiaActual != null && membresiaActual.FechaFin > DateTime.Now)
                ? membresiaActual.FechaFin.AddDays(1)
                : DateTime.Now;

            ViewBag.SugerenciaInicio = sugerencia.ToString("yyyy-MM-dd");

            return View();
        }

        // ===================== SIMULADOR =====================
        public async Task<IActionResult> SimuladorPago(int idTarifa, DateTime f1, DateTime f2)
        {
            var tarifa = await _context.Tarifas
                .FirstOrDefaultAsync(t => t.IdTarifa == idTarifa);

            if (tarifa == null)
                return RedirectToAction("Create");

            ViewBag.IdTarifa = idTarifa;
            ViewBag.NombreMembresia = $"{tarifa.TipoVehiculo} - {tarifa.TipoMembresia}";
            ViewBag.F1 = f1;
            ViewBag.F2 = f2;

            return View(tarifa);
        }

        // ===================== CONFIRMAR PAGO =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarPago(int idTarifa, DateTime fechaInicio, DateTime fechaFin)
        {
            var usuario = User.Identity?.Name;

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Correo == usuario);

            if (cliente == null)
                return RedirectToAction("Index", "Home");

            var nueva = new Membresia
            {
                IdCliente = cliente.IdCliente,
                IdTarifa = idTarifa,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Estado = "Activo",
                UsuarioLogueado = usuario
            };

            _context.Membresias.Add(nueva);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }

        // ===================== CANCELAR =====================
        public async Task<IActionResult> Cancelar(int? id)
        {
            if (id == null) return NotFound();

            var m = await _context.Membresias
                .Include(x => x.Tarifa)
                .FirstOrDefaultAsync(x => x.IdMembresia == id);

            if (m == null) return NotFound();

            return View(m);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarCancelacion(int IdMembresia)
        {
            var m = await _context.Membresias.FindAsync(IdMembresia);

            if (m != null)
            {
                m.Estado = "Cancelado";
                _context.Update(m);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "Home");
        }

        // ===================== EDIT (ADMIN) =====================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var membresia = await _context.Membresias.FindAsync(id);
            if (membresia == null) return NotFound();

            var tarifas = await _context.Tarifas
                .Select(t => new
                {
                    t.IdTarifa,
                    Texto = $"{t.TipoVehiculo} - {t.TipoMembresia}"
                })
                .ToListAsync();

            ViewData["IdTarifa"] = new SelectList(tarifas, "IdTarifa", "Texto", membresia.IdTarifa);

            return View(membresia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Membresia membresia)
        {
            if (id != membresia.IdMembresia) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(membresia);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(membresia);
        }

        // ===================== DELETE (ADMIN) =====================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var membresia = await _context.Membresias
                .Include(m => m.Tarifa)
                .FirstOrDefaultAsync(m => m.IdMembresia == id);

            if (membresia == null) return NotFound();

            return View(membresia);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int IdMembresia)
        {
            var membresia = await _context.Membresias.FindAsync(IdMembresia);

            if (membresia != null)
            {
                _context.Membresias.Remove(membresia);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
