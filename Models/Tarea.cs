using System.ComponentModel.DataAnnotations;

namespace TaskFlowWeb.Models
{
    public class Tarea
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Required]
        public string Prioridad { get; set; } = "Media";

        [Required]
        public string Estado { get; set; } = "Pendiente";

        [DataType(DataType.Date)]
        public DateTime FechaLimite { get; set; } = DateTime.Now.AddDays(3);

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
