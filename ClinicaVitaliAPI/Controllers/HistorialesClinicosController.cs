using Microsoft.AspNetCore.Mvc;
using ClinicaVitaliAPI.Models;
using ClinicaVitaliAPI.Services;

namespace ClinicaVitaliAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistorialesClinicosController : ControllerBase
    {
        private readonly HistorialClinicoService _servicio;

        public HistorialesClinicosController(HistorialClinicoService servicio)
        {
            _servicio = servicio;
        }

        /// Obtiene todos los historiales clínicos
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var historiales = await _servicio.ObtenerTodos();
            return Ok(historiales);
        }

        /// Obtiene un historial por su ID único
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var historial = await _servicio.ObtenerPorId(id);
            if (historial == null) return NotFound($"No existe un historial con id {id}");
            return Ok(historial);
        }

        /// Crea un nuevo registro en el historial clínico
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] HistorialClinico historial)
        {
            var creado = await _servicio.Crear(historial);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.id }, creado);
        }

        /// Actualiza solo los campos que se envíen con valor
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] HistorialClinico historial)
        {
            var actualizado = await _servicio.Actualizar(id, historial);
            if (actualizado == null) return NotFound($"No existe un historial con id {id}");
            return Ok(actualizado);
        }
    }
}