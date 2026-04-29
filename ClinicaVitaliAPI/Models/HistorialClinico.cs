using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVitaliAPI.Models
{
    public class HistorialClinico
    {
        [Key]
        public int id { get; set; }

        [Required]
        public int idPaciente { get; set; }

        [Required]
        public int idMedico { get; set; }

        public string diagnostico { get; set; } = string.Empty;

        public string tratamiento { get; set; } = string.Empty;

        public DateTime fechaConsulta { get; set; } = DateTime.Now;

        [ForeignKey("idPaciente")]
        public Paciente? Paciente { get; set; }

        [ForeignKey("idMedico")]
        public Medico? Medico { get; set; }
    }
}