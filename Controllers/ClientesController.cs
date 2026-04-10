using Microsoft.AspNetCore.Authorization;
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
    [Authorize]
    public class ClientesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientesController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool EsAdmin() => User.Identity.Name == "admin@parqueadero.com" || User.IsInRole("Admin");

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            var query = _context.Clientes.Include(c => c.Empresa).AsQueryable();
            if (!EsAdmin())
            {
                query = query.Where(c => c.Correo == User.Identity.Name);
            }
            return View(await query.ToListAsync());
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _context.Clientes.Include(c => c.Empresa).FirstOrDefaultAsync(m => m.IdCliente == id);
            if (cliente == null) return NotFound();
            if (!EsAdmin() && cliente.Correo != User.Identity.Name) return Forbid();
            return View(cliente);
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            ViewData["IdEmpresa"] = new SelectList(_context.Empresas, "IdEmpresa", "NombreEmpresa");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCliente,TipoDocumento,Documento,NombreCompleto,Correo,Telefono,IdEmpresa")] Cliente cliente)
        {
            if (!EsAdmin()) cliente.Correo = User.Identity.Name;

            if (cliente.Documento != null && cliente.NombreCompleto != null)
            {
                _context.Add(cliente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdEmpresa"] = new SelectList(_context.Empresas, "IdEmpresa", "NombreEmpresa", cliente.IdEmpresa);
            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _context.Clientes.Include(c => c.Empresa).FirstOrDefaultAsync(c => c.IdCliente == id);
            if (cliente == null) return NotFound();
            if (!EsAdmin() && cliente.Correo != User.Identity.Name) return Forbid();

            ViewData["IdEmpresa"] = new SelectList(_context.Empresas, "IdEmpresa", "NombreEmpresa", cliente.IdEmpresa);
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCliente,TipoDocumento,Documento,NombreCompleto,Correo,Telefono,IdEmpresa")] Cliente cliente)
        {
            if (id != cliente.IdCliente) return NotFound();

            // Obtenemos los datos actuales para proteger campos sensibles
            var clienteDb = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.IdCliente == id);
            if (clienteDb == null) return NotFound();

            if (!EsAdmin())
            {
                // CAMPOS BLOQUEADOS: Se restauran los de la DB
                cliente.Documento = clienteDb.Documento;
                cliente.TipoDocumento = clienteDb.TipoDocumento;
                cliente.IdEmpresa = clienteDb.IdEmpresa;

                // CAMPOS EDITABLES: NombreCompleto, Correo y Telefono (vienen del Bind)
            }

            if (cliente.Documento != null && cliente.NombreCompleto != null)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.IdCliente)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdEmpresa"] = new SelectList(_context.Empresas, "IdEmpresa", "NombreEmpresa", cliente.IdEmpresa);
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || !EsAdmin()) return Forbid();
            var cliente = await _context.Clientes.Include(c => c.Empresa).FirstOrDefaultAsync(m => m.IdCliente == id);
            return (cliente == null) ? NotFound() : View(cliente);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!EsAdmin()) return Forbid();
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null) { _context.Clientes.Remove(cliente); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id) => _context.Clientes.Any(e => e.IdCliente == id);
    }
}