using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVitaliAPI.Models
{
    public class CitaMedica
    {
        [Key]
        public int id { get; set; }

        [Required]
        public int idPaciente { get; set; }

        [Required]
        public int idMedico { get; set; }

        public DateTime fecha { get; set; }

        public TimeSpan hora { get; set; }

        public string especialidad { get; set; } = string.Empty;

        // valores válidos: Confirmada, Cancelada, Pendiente
        public string estado { get; set; } = "Pendiente";

        [ForeignKey("idPaciente")]
        public Paciente? Paciente { get; set; }

        [ForeignKey("idMedico")]
        public Medico? Medico { get; set; }
    }
}