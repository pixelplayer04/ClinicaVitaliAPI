using System.ComponentModel.DataAnnotations;

namespace ClinicaVitaliAPI.Models
{
    public class Paciente
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string nombre { get; set; } = string.Empty;

        [Required]
        public string cedula { get; set; } = string.Empty;

        public DateTime fechaNacimiento { get; set; }

        // valores válidos: Masculino, Femenino, Otro
        public string genero { get; set; } = string.Empty;

        public string direccion { get; set; } = string.Empty;

        public string telefono { get; set; } = string.Empty;

        public string correo { get; set; } = string.Empty;

        public string estadoClinico { get; set; } = string.Empty;

        public DateTime fechaRegistro { get; set; } = DateTime.Now;
    }
}