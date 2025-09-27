using System.ComponentModel.DataAnnotations;

namespace PortalInmobiliario.Models
{
    public class Inmueble
    {
        public int Id { get; set; }
        
        [Required, MaxLength(20)]
        public string? Codigo { get; set; }  // Debe ser único
        
        [Required, MaxLength(100)]
        public string? Titulo { get; set; }
        
        public string? Imagen { get; set; }
        
        [Required]
        public string? Tipo { get; set; }  // "Departamento", "Casa", "Oficina", "Local"
        
        [Required, MaxLength(50)]
        public string? Ciudad { get; set; }
        
        [Required, MaxLength(200)]
        public string? Direccion { get; set; }
        
        [Range(0, 10)]
        public int Dormitorios { get; set; }
        
        [Range(0, 10)]
        public int Banos { get; set; }
        
        [Range(0.1, double.MaxValue, ErrorMessage = "Los metros cuadrados deben ser mayores a 0")]
        public decimal MetrosCuadrados { get; set; }
        
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }
        
        public bool Activo { get; set; } = true;

        // Relaciones
        public ICollection<Visita> Visitas { get; set; } = new List<Visita>();
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}