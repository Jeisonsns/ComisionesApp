using System.ComponentModel.DataAnnotations;

namespace ComisionesApp.Models
{
    public class ComisionRequest
    {
        [Required(ErrorMessage = "El monto de ventas es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero.")]
        public decimal MontoVentas { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un pais.")]
        public string? Pais { get; set; }
    }
}
