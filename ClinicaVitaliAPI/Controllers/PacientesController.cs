using Microsoft.AspNetCore.Mvc;
using ClinicaVitaliAPI.Models;
using ClinicaVitaliAPI.Services;

namespace ClinicaVitaliAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly PacienteService _servicio;

        public PacientesController(PacienteService servicio)
        {
            _servicio = servicio;
        }

        /// Obtiene todos los pacientes registrados
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var pacientes = await _servicio.ObtenerTodos();
            return Ok(pacientes);
        }

        /// Obtiene un paciente por su ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var paciente = await _servicio.ObtenerPorId(id);
            if (paciente == null) return NotFound($"No existe un paciente con id {id}");
            return Ok(paciente);
        }

        /// Busca un paciente por número de cédula
        [HttpGet("cedula/{cedula}")]
        public async Task<IActionResult> ObtenerPorCedula(string cedula)
        {
            var paciente = await _servicio.ObtenerPorCedula(cedula);
            if (paciente == null) return NotFound($"No existe un paciente con cédula {cedula}");
            return Ok(paciente);
        }

        /// Registra un nuevo paciente
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Paciente paciente)
        {
            var creado = await _servicio.Crear(paciente);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.id }, creado);
        }

        /// Actualiza solo los campos que se envíen con valor
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] Paciente paciente)
        {
            var actualizado = await _servicio.Actualizar(id, paciente);
            if (actualizado == null) return NotFound($"No existe un paciente con id {id}");
            return Ok(actualizado);
        }

        /// Elimina un paciente por ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _servicio.Eliminar(id);
            if (!eliminado) return NotFound($"No existe un paciente con id {id}");
            return NoContent();
        }
    }
}