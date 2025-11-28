using System;
using System.ComponentModel.DataAnnotations;

namespace OpticaDG.Models
{
    public class Cita
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del paciente es obligatorio")]
        [StringLength(100)]
        public string PacienteNombre { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "Fecha y hora es obligatoria")]
        [Display(Name = "Fecha y Hora")]
        public DateTime FechaHora { get; set; }

        [StringLength(200)]
        public string Motivo { get; set; }

        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Confirmada, Cancelada

        public string Observaciones { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
