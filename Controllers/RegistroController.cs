using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ParkID.Data;
using ParkID.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkID.Controllers
{
    public class RegistroController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistroController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===============================
        // 🚗 VISTA ENTRADA
        // ===============================
        public IActionResult RegistroEntrada() => View();

        // ===============================
        // 🚗 REGISTRAR INGRESO
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarIngreso(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                return RedirectToAction(nameof(RegistroEntrada));

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v => v.Placa == placa);

            if (vehiculo == null)
            {
                TempData["Error"] = "Vehículo no registrado.";
                return RedirectToAction(nameof(RegistroEntrada));
            }

            // 🔴 VALIDACIÓN: evitar doble ingreso
            var yaDentro = await _context.Registros
                .AnyAsync(r => r.IdVehiculo == vehiculo.IdVehiculo && r.FechaSalida == null);

            if (yaDentro)
            {
                TempData["Error"] = "El vehículo ya está dentro del parqueadero.";
                return RedirectToAction(nameof(RegistroEntrada));
            }

            // 🔥 VALIDACIÓN: membresía activa
            var tieneMembresiaActiva = await _context.Membresias
                .AnyAsync(m =>
                    (m.IdCliente == vehiculo.IdCliente) &&
                    m.Estado == "Activo" &&
                    m.FechaFin >= DateTime.Now);

            if (!tieneMembresiaActiva)
            {
                TempData["Error"] = "No tienes una membresía activa o está vencida.";
                return RedirectToAction(nameof(RegistroEntrada));
            }

            // Traducción de tipo
            string tipoParaBuscarPuesto = vehiculo.TipoVehiculo switch
            {
                "Automóvil" => "Automóvil",
                "Motocicleta" => "Motocicleta",
                "Bicicleta" or "MotoElectrica" or "Scooter" => "Eco-Movilidad",
                _ => vehiculo.TipoVehiculo
            };

            var puesto = await _context.Puestos
                .FirstOrDefaultAsync(p =>
                    p.TipoVehiculo == tipoParaBuscarPuesto &&
                    p.EstadoPuesto.ToLower().Trim() == "disponible");

            if (puesto == null)
            {
                TempData["Error"] = $"Sin cupos disponibles para {vehiculo.TipoVehiculo}.";
                return RedirectToAction(nameof(RegistroEntrada));
            }

            try
            {
                puesto.EstadoPuesto = "Ocupado";

                var nuevoRegistro = new Registro
                {
                    IdVehiculo = vehiculo.IdVehiculo,
                    IdPuesto = puesto.IdPuesto,
                    FechaEntrada = DateTime.Now
                };

                _context.Registros.Add(nuevoRegistro);

                await _context.SaveChangesAsync();

                TempData["Success"] = $"¡Bienvenido! Puesto {puesto.CodigoPuesto} asignado.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al registrar ingreso: " + ex.Message;
                throw;
            }

            return RedirectToAction(nameof(RegistroEntrada));
        }

        // ===============================
        // 🚪 VISTA SALIDA
        // ===============================
        public IActionResult RegistroSalida() => View();

        // ===============================
        // 🚪 REGISTRAR SALIDA
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarSalida(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                return RedirectToAction(nameof(RegistroSalida));

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v => v.Placa == placa);

            if (vehiculo == null)
            {
                TempData["Error"] = "Vehículo no encontrado.";
                return RedirectToAction(nameof(RegistroSalida));
            }

            var registro = await _context.Registros
                .FirstOrDefaultAsync(r => r.IdVehiculo == vehiculo.IdVehiculo && r.FechaSalida == null);

            if (registro == null)
            {
                TempData["Error"] = "El vehículo no está dentro del parqueadero.";
                return RedirectToAction(nameof(RegistroSalida));
            }

            try
            {
                registro.FechaSalida = DateTime.Now;

                // 🔥 SIN COBRO
                registro.ValorPagado = 0;

                var puesto = await _context.Puestos.FindAsync(registro.IdPuesto);
                if (puesto != null)
                {
                    puesto.EstadoPuesto = "Disponible";
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Salida registrada correctamente (sin costo - membresía activa).";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al registrar salida: " + ex.Message;
                throw;
            }

            return RedirectToAction(nameof(RegistroSalida));
        }

        // ===============================
        // 📊 HISTORIAL
        // ===============================
        public async Task<IActionResult> Index()
        {
            var registros = _context.Registros
                .Include(r => r.Puesto)
                .Include(r => r.Vehiculo)
                .OrderByDescending(r => r.FechaEntrada);

            return View(await registros.ToListAsync());
        }

        // ===============================
        // 🔍 DETALLES
        // ===============================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var registro = await _context.Registros
                .Include(r => r.Puesto)
                .Include(r => r.Vehiculo)
                .FirstOrDefaultAsync(m => m.IdRegistro == id);

            return registro == null ? NotFound() : View(registro);
        }

        // ===============================
        // ⚙️ ADMIN (OPCIONAL)
        // ===============================
        public IActionResult Create()
        {
            ViewData["IdPuesto"] = new SelectList(_context.Puestos, "IdPuesto", "CodigoPuesto");
            ViewData["IdVehiculo"] = new SelectList(_context.Vehiculos, "IdVehiculo", "Placa");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdRegistro,IdVehiculo,IdPuesto,FechaEntrada,FechaSalida,ValorPagado")] Registro registro)
        {
            ModelState.Remove("Vehiculo");
            ModelState.Remove("Puesto");

            if (ModelState.IsValid)
            {
                _context.Add(registro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(registro);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var registro = await _context.Registros.FindAsync(id);

            ViewData["IdPuesto"] = new SelectList(_context.Puestos, "IdPuesto", "CodigoPuesto", registro.IdPuesto);
            ViewData["IdVehiculo"] = new SelectList(_context.Vehiculos, "IdVehiculo", "Placa", registro.IdVehiculo);

            return View(registro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Registro registro)
        {
            if (id != registro.IdRegistro) return NotFound();

            ModelState.Remove("Vehiculo");
            ModelState.Remove("Puesto");

            if (ModelState.IsValid)
            {
                _context.Update(registro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(registro);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var registro = await _context.Registros
                .Include(r => r.Puesto)
                .Include(r => r.Vehiculo)
                .FirstOrDefaultAsync(m => m.IdRegistro == id);

            return View(registro);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var registro = await _context.Registros.FindAsync(id);

            if (registro != null)
            {
                var puesto = await _context.Puestos.FindAsync(registro.IdPuesto);

                if (puesto != null)
                {
                    puesto.EstadoPuesto = "Disponible";
                }

                _context.Registros.Remove(registro);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}