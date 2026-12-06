using DSW1_T2_GantuDiego.Models;
using DSW1_T2_GantuDiego.Repositories;

namespace DSW1_T2_GantuDiego.Services;

public class VehiculoService : IVehiculoService
{
    private readonly IVehiculoRepository _vehiculoRepository;

    public VehiculoService(IVehiculoRepository vehiculoRepository)
    {
        _vehiculoRepository = vehiculoRepository;
    }

    public IEnumerable<Vehiculo> ListarVehiculos()
    {
        return _vehiculoRepository.ListarVehiculos();
    }

    public Vehiculo? ObtenerPorId(int id)
    {
        return _vehiculoRepository.ObtenerPorId(id);
    }

    public int RegistrarVehiculo(Vehiculo vehiculo)
    {
        return _vehiculoRepository.RegistrarVehiculo(vehiculo);
    }

    public void ActualizarVehiculo(Vehiculo vehiculo)
    {
        _vehiculoRepository.ActualizarVehiculo(vehiculo);
    }

    public void EliminarVehiculo(int id)
    {
        _vehiculoRepository.EliminarVehiculo(id);
    }

    public IEnumerable<Vehiculo> BuscarVehiculos(string? marca, string? modelo)
    {
        return _vehiculoRepository.BuscarVehiculos(marca, modelo);
    }

    public bool ReservarVehiculo(int id, out string mensaje)
    {
        var vehiculo = _vehiculoRepository.ObtenerPorId(id);
        if (vehiculo == null)
        {
            mensaje = "Vehículo no encontrado.";
            return false;
        }
        if (!string.Equals(vehiculo.Estado, "Disponible", StringComparison.OrdinalIgnoreCase))
        {
            mensaje = "El vehículo no está disponible para reservar.";
            return false;
        }
        vehiculo.Estado = "Reservado";
        _vehiculoRepository.ActualizarVehiculo(vehiculo);
        mensaje = "Vehículo reservado correctamente.";
        return true;
    }

    public bool FinalizarReserva(int id, out string mensaje)
    {
        var vehiculo = _vehiculoRepository.ObtenerPorId(id);
        if (vehiculo == null)
        {
            mensaje = "Vehículo no encontrado.";
            return false;
        }
        if (!string.Equals(vehiculo.Estado, "Reservado", StringComparison.OrdinalIgnoreCase))
        {
            mensaje = "El vehículo no se encuentra reservado.";
            return false;
        }
        vehiculo.Estado = "Disponible";
        _vehiculoRepository.ActualizarVehiculo(vehiculo);
        mensaje = "Reserva finalizada. El vehículo ahora está Disponible.";
        return true;
    }
}