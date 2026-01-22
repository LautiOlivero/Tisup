using System.ComponentModel.DataAnnotations;
namespace Tisup.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es muy importante para el seguimiento")]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes describir el problema")]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // --- RELACIONES ---

        // Relación con Estado
        [Display(Name = "Estado")]
        public int EstadoId { get; set; }
        public Estado? Estado { get; set; }

        // Relación con Empleado
        [Display(Name = "Técnico Asignado")]
        public int EmpleadoId { get; set; }
        public Empleado? Empleado { get; set; }
    }
}
