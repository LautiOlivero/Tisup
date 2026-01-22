using System.ComponentModel.DataAnnotations;
using System.Net.Sockets;
namespace Tisup.Models
{
    public class Estado
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del estado es obligatorio")]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        // Relación: Un estado puede tener muchos tickets
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
