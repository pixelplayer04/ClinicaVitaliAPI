using System.ComponentModel.DataAnnotations;

namespace ClinicaVitaliAPI.Models
{
    public class Medico
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string nombre { get; set; } = string.Empty;

        [Required]
        public string cedulaProfesional { get; set; } = string.Empty;

        public string especialidad { get; set; } = string.Empty;

        public string telefono { get; set; } = string.Empty;

        public string correo { get; set; } = string.Empty;

        // ejemplo: "Lunes a Viernes 8am-5pm"
        public string horarioConsulta { get; set; } = string.Empty;

        // valores válidos: Activo, Inactivo
        public string estado { get; set; } = "Activo";
    }
}