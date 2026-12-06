using System.Data;
using Microsoft.Data.SqlClient;
using DSW1_T2_GantuDiego.Models;

namespace DSW1_T2_GantuDiego.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly IConfiguration _configuration;

    public VehiculoRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IEnumerable<Vehiculo> ListarVehiculos()
    {
        List<Vehiculo> vehiculos = new List<Vehiculo>();
        using (SqlConnection sqlConnection = new SqlConnection(_configuration["ConnectionStrings:BD"]))
        {
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand("usp_ListarVehiculos", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            while (sqlDataReader.Read())
            {
                vehiculos.Add(new Vehiculo()
                {
                    Id = sqlDataReader.GetInt32(0),
                    Placa = sqlDataReader.GetString(1),
                    Marca = sqlDataReader.GetString(2),
                    Modelo = sqlDataReader.GetString(3),
                    Anio = sqlDataReader.GetInt32(4),
                    Precio = sqlDataReader.GetDecimal(5),
                    Estado = sqlDataReader.GetString(6)
                });
            }
        }
        return vehiculos;
    }

    public Vehiculo? ObtenerPorId(int id)
    {
        return ListarVehiculos().FirstOrDefault(v => v.Id == id);
    }

    public int RegistrarVehiculo(Vehiculo vehiculo)
    {
        int nuevoId = 0;
        using (SqlConnection sqlConnection = new SqlConnection(_configuration["ConnectionStrings:BD"]))
        {
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand("usp_RegistrarVehiculo", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@Placa", vehiculo.Placa);
            sqlCommand.Parameters.AddWithValue("@Marca", vehiculo.Marca);
            sqlCommand.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
            sqlCommand.Parameters.AddWithValue("@Anio", vehiculo.Anio);
            sqlCommand.Parameters.AddWithValue("@Precio", vehiculo.Precio);
            sqlCommand.Parameters.AddWithValue("@Estado", vehiculo.Estado);
            object? result = sqlCommand.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                nuevoId = Convert.ToInt32(result);
            }
        }
        return nuevoId;
    }

    public void ActualizarVehiculo(Vehiculo vehiculo)
    {
        using (SqlConnection sqlConnection = new SqlConnection(_configuration["ConnectionStrings:BD"]))
        {
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand("usp_ActualizarVehiculo", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@Id", vehiculo.Id);
            sqlCommand.Parameters.AddWithValue("@Placa", vehiculo.Placa);
            sqlCommand.Parameters.AddWithValue("@Marca", vehiculo.Marca);
            sqlCommand.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
            sqlCommand.Parameters.AddWithValue("@Anio", vehiculo.Anio);
            sqlCommand.Parameters.AddWithValue("@Precio", vehiculo.Precio);
            sqlCommand.Parameters.AddWithValue("@Estado", vehiculo.Estado);
            sqlCommand.ExecuteNonQuery();
        }
    }

    public void EliminarVehiculo(int id)
    {
        using (SqlConnection sqlConnection = new SqlConnection(_configuration["ConnectionStrings:BD"]))
        {
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand("usp_EliminarVehiculo", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@Id", id);
            sqlCommand.ExecuteNonQuery();
        }
    }

    public IEnumerable<Vehiculo> BuscarVehiculos(string? marca, string? modelo)
    {
        var consulta = ListarVehiculos().AsEnumerable();
        if (!string.IsNullOrWhiteSpace(marca))
        {
            consulta = consulta.Where(v => v.Marca.Contains(marca.Trim(), StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(modelo))
        {
            consulta = consulta.Where(v => v.Modelo.Contains(modelo.Trim(), StringComparison.OrdinalIgnoreCase));
        }
        return consulta.ToList();
    }
}