using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
namespace Tisup.Models
{
    public class Empleado
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del empleado es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        public string Area { get; set; } = "Soporte Técnico";

        // Relación: Un empleado puede tener muchos tickets asignados
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
