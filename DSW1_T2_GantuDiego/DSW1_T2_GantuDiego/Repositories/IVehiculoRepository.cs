using DSW1_T2_GantuDiego.Models;

namespace DSW1_T2_GantuDiego.Repositories;

public interface IVehiculoRepository
{
    IEnumerable<Vehiculo> ListarVehiculos();
    Vehiculo? ObtenerPorId(int id);
    int RegistrarVehiculo(Vehiculo vehiculo);
    void ActualizarVehiculo(Vehiculo vehiculo);
    void EliminarVehiculo(int id);
    IEnumerable<Vehiculo> BuscarVehiculos(string? marca, string? modelo);
}