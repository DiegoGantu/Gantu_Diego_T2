using Microsoft.AspNetCore.Mvc;
using DSW1_T2_GantuDiego.Models;
using DSW1_T2_GantuDiego.Services;

namespace DSW1_T2_GantuDiego.Controllers;

public class VehiculoController : Controller
{
    private readonly IVehiculoService _vehiculoService;

    public VehiculoController(IVehiculoService vehiculoService)
    {
        _vehiculoService = vehiculoService;
    }

    public IActionResult Index()
    {
        var lista = _vehiculoService.ListarVehiculos();
        return View(lista);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Vehiculo { Estado = "Disponible" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Vehiculo vehiculo)
    {
        if (!ModelState.IsValid)
        {
            return View(vehiculo);
        }
        _vehiculoService.RegistrarVehiculo(vehiculo);
        TempData["Mensaje"] = "Vehículo registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Editar(int id)
    {
        var vehiculo = _vehiculoService.ObtenerPorId(id);
        if (vehiculo == null)
        {
            TempData["Mensaje"] = "Vehículo no encontrado.";
            return RedirectToAction(nameof(Index));
        }
        return View(vehiculo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(Vehiculo vehiculo)
    {
        if (!ModelState.IsValid)
        {
            return View(vehiculo);
        }
        _vehiculoService.ActualizarVehiculo(vehiculo);
        TempData["Mensaje"] = "Vehículo actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        _vehiculoService.EliminarVehiculo(id);
        TempData["Mensaje"] = "Vehículo eliminado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Buscar(string? marca, string? modelo)
    {
        ViewBag.Marca = marca;
        ViewBag.Modelo = modelo;
        var resultados = _vehiculoService.BuscarVehiculos(marca, modelo);
        return View("Index", resultados);
    }

    [HttpGet]
    public IActionResult Detalle(int id)
    {
        var vehiculo = _vehiculoService.ObtenerPorId(id);
        if (vehiculo == null)
        {
            TempData["Mensaje"] = "Vehículo no encontrado.";
            return RedirectToAction(nameof(Index));
        }
        return View(vehiculo);
    }

    [HttpPost("/Vehiculo/Reservar/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult Reservar(int id)
    {
        _vehiculoService.ReservarVehiculo(id, out string mensaje);
        TempData["Mensaje"] = mensaje;
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost("/Vehiculo/FinalizarReserva/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult FinalizarReserva(int id)
    {
        _vehiculoService.FinalizarReserva(id, out string mensaje);
        TempData["Mensaje"] = mensaje;
        return RedirectToAction(nameof(Detalle), new { id });
    }
}