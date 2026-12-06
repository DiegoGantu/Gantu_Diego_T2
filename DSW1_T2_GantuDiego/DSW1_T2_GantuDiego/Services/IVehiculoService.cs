using DSW1_T2_GantuDiego.Models;

namespace DSW1_T2_GantuDiego.Services;

public interface IVehiculoService
{
    IEnumerable<Vehiculo> ListarVehiculos();
    Vehiculo? ObtenerPorId(int id);
    int RegistrarVehiculo(Vehiculo vehiculo);
    void ActualizarVehiculo(Vehiculo vehiculo);
    void EliminarVehiculo(int id);
    IEnumerable<Vehiculo> BuscarVehiculos(string? marca, string? modelo);
    bool ReservarVehiculo(int id, out string mensaje);
    bool FinalizarReserva(int id, out string mensaje);
}