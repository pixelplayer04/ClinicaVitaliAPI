using Microsoft.AspNetCore.Mvc;
using ClinicaVitaliAPI.Models;
using ClinicaVitaliAPI.Services;

namespace ClinicaVitaliAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitasMedicasController : ControllerBase
    {
        private readonly CitaMedicaService _servicio;

        public CitasMedicasController(CitaMedicaService servicio)
        {
            _servicio = servicio;
        }

        /// <summary>Obtiene todas las citas médicas</summary>
        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var citas = await _servicio.ObtenerTodas();
            return Ok(citas);
        }

        /// <summary>Obtiene una cita por su ID único</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var cita = await _servicio.ObtenerPorId(id);
            if (cita == null) return NotFound($"No existe una cita con id {id}");
            return Ok(cita);
        }

        /// <summary>Registra una nueva cita médica</summary>
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CitaMedica cita)
        {
            var creada = await _servicio.Crear(cita);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.id }, creada);
        }

        /// <summary>Actualiza solo los campos que se envíen con valor</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CitaMedica cita)
        {
            var actualizada = await _servicio.Actualizar(id, cita);
            if (actualizada == null) return NotFound($"No existe una cita con id {id}");
            return Ok(actualizada);
        }

        /// <summary>Elimina una cita por ID</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminada = await _servicio.Eliminar(id);
            if (!eliminada) return NotFound($"No existe una cita con id {id}");
            return NoContent();
        }
    }
}