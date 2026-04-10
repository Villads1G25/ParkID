using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParkID.Data;
using ParkID.Models;
using System.Diagnostics;

namespace ParkID.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var emailUsuario = User.Identity?.Name ?? "";

            bool esAdmin = emailUsuario == "admin@parqueadero.com" || User.IsInRole("Admin");

            if (esAdmin)
            {
                return RedirectToAction("AdminDashboard");
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Correo == emailUsuario);

            if (cliente == null || cliente.IdEmpresa == null)
            {
                ViewBag.NecesitaRegistro = true;
                ViewBag.MensajeAviso = "vincular tu cuenta a una Empresa u Oficina del edificio";
                ViewBag.ControllerAviso = "Clientes";
                ViewBag.ActionAviso = (cliente == null) ? "Create" : "Edit";
                ViewBag.RouteId = (cliente != null) ? cliente.IdCliente : (int?)null;
                return View();
            }

            var tieneVehiculo = await _context.Vehiculos
                .AnyAsync(v => v.UsuarioLogueado == emailUsuario || v.IdCliente == cliente.IdCliente);

            if (!tieneVehiculo)
            {
                ViewBag.NecesitaRegistro = true;
                ViewBag.MensajeAviso = "registrar tu vehículo para poder autorizar tu ingreso";
                ViewBag.ControllerAviso = "Vehiculo";
                ViewBag.ActionAviso = "Create";
                return View();
            }

            var tieneMembresia = await _context.Membresias
                .AnyAsync(m => m.UsuarioLogueado == emailUsuario || m.IdCliente == cliente.IdCliente);

            if (!tieneMembresia)
            {
                ViewBag.NecesitaRegistro = true;
                ViewBag.MensajeAviso = "seleccionar un plan de membresía para activar tu acceso";
                ViewBag.ControllerAviso = "Membresias";
                ViewBag.ActionAviso = "Create";
                return View();
            }

            ViewBag.NecesitaRegistro = false;
            return View();
        }

        // ===============================
        // 🧾 QR DEL USUARIO
        // ===============================
        [HttpGet]
        public IActionResult MiQR()
        {
            var nombreUsuario = User.Identity?.Name ?? "";

            var vehiculos = _context.Vehiculos
                .Where(v => v.UsuarioLogueado == nombreUsuario)
                .ToList();

            if (!vehiculos.Any())
                return Content("No tienes vehículos registrados.");

            // 🔥 CORRECCIÓN AQUÍ
            string infoQR = $"ParkID | {nombreUsuario} | Vehículos: ";

            foreach (var v in vehiculos)
            {
                infoQR += $"{v.Placa} ({v.TipoVehiculo}) | ";
            }

            using (var qrGenerator = new QRCoder.QRCodeGenerator())
            {
                var qrData = qrGenerator.CreateQrCode(infoQR, QRCoder.QRCodeGenerator.ECCLevel.Q);
                var qrCode = new QRCoder.PngByteQRCode(qrData);
                byte[] qrBytes = qrCode.GetGraphic(20);

                string base64 = Convert.ToBase64String(qrBytes);
                ViewBag.QRCode = $"data:image/png;base64,{base64}";
            }

            return View();
        }

        // ===============================
        // 🧑‍💼 DASHBOARD ADMIN
        // ===============================
        public async Task<IActionResult> AdminDashboard()
        {
            bool esAdmin = User.Identity?.Name == "admin@parqueadero.com" || User.IsInRole("Admin");
            if (!esAdmin) return RedirectToAction("Index");

            // 📊 GENERALES
            ViewBag.TotalUsuarios = await _context.Clientes.CountAsync();

            ViewBag.MembresiasActivas = await _context.Membresias
                .CountAsync(m => m.Estado == "Activo");

            DateTime hoy = DateTime.Now;
            DateTime proximaSemana = hoy.AddDays(7);

            ViewBag.VencimientosProximos = await _context.Membresias
                .CountAsync(m => m.Estado == "Activo" && m.FechaFin <= proximaSemana && m.FechaFin >= hoy);

            var sumaIngresos = await _context.Pagos.SumAsync(p => (decimal?)p.Monto) ?? 0;
            ViewBag.Ingresos = sumaIngresos.ToString("N0");

            // 🚗 OCUPACIÓN
            ViewBag.TotalCarros = await _context.Puestos.CountAsync(p => p.TipoVehiculo == "Automóvil");
            ViewBag.OcupadosCarros = await _context.Puestos.CountAsync(p => p.TipoVehiculo == "Automóvil" && p.EstadoPuesto == "Ocupado");

            ViewBag.TotalMotos = await _context.Puestos.CountAsync(p => p.TipoVehiculo == "Motocicleta");
            ViewBag.OcupadosMotos = await _context.Puestos.CountAsync(p => p.TipoVehiculo == "Motocicleta" && p.EstadoPuesto == "Ocupado");

            ViewBag.TotalEco = await _context.Puestos.CountAsync(p => p.TipoVehiculo == "Eco-Movilidad");
            ViewBag.OcupadosEco = await _context.Puestos.CountAsync(p => p.TipoVehiculo == "Eco-Movilidad" && p.EstadoPuesto == "Ocupado");

            ViewBag.DisponiblesCarros = ViewBag.TotalCarros - ViewBag.OcupadosCarros;
            ViewBag.DisponiblesMotos = ViewBag.TotalMotos - ViewBag.OcupadosMotos;
            ViewBag.DisponiblesEco = ViewBag.TotalEco - ViewBag.OcupadosEco;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}