using System.ComponentModel.DataAnnotations;

namespace DSW1_T2_GantuDiego.Models;

public class Vehiculo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La placa es obligatoria.")]
    [StringLength(10, ErrorMessage = "La placa no puede superar los 10 caracteres.")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "La marca es obligatoria.")]
    [StringLength(60, ErrorMessage = "La marca no puede superar los 60 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(60, ErrorMessage = "El modelo no puede superar los 60 caracteres.")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El año es obligatorio.")]
    [Range(1900, 2027, ErrorMessage = "Ingrese un año válido.")]
    public int Anio { get; set; }

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor que cero.")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^(Disponible|Reservado|Mantenimiento)$", ErrorMessage = "El estado solamente puede ser Disponible, Reservado o Mantenimiento.")]
    public string Estado { get; set; } = "Disponible";
}