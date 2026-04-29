using Microsoft.AspNetCore.Mvc;
using ClinicaVitaliAPI.Models;
using ClinicaVitaliAPI.Services;

namespace ClinicaVitaliAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicosController : ControllerBase
    {
        private readonly MedicoService _servicio;

        public MedicosController(MedicoService servicio)
        {
            _servicio = servicio;
        }

        /// Obtiene todos los médicos
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var medicos = await _servicio.ObtenerTodos();
            return Ok(medicos);
        }

        /// Obtiene un médico por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var medico = await _servicio.ObtenerPorId(id);
            if (medico == null) return NotFound($"No existe un médico con id {id}");
            return Ok(medico);
        }

        /// Registra un nuevo médico
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Medico medico)
        {
            var creado = await _servicio.Crear(medico);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.id }, creado);
        }

        /// Actualiza solo los campos que se envíen con valor
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] Medico medico)
        {
            var actualizado = await _servicio.Actualizar(id, medico);
            if (actualizado == null) return NotFound($"No existe un médico con id {id}");
            return Ok(actualizado);
        }

        /// Elimina un médico por ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _servicio.Eliminar(id);
            if (!eliminado) return NotFound($"No existe un médico con id {id}");
            return NoContent();
        }
    }
}