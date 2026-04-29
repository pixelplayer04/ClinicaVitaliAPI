using Microsoft.EntityFrameworkCore;
using ClinicaVitaliAPI.Data;
using ClinicaVitaliAPI.Models;

namespace ClinicaVitaliAPI.Services
{
    public class HistorialClinicoService
    {
        private readonly AppDbContext _db;

        public HistorialClinicoService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<HistorialClinico>> ObtenerTodos()
        {
            return await _db.HistorialesClinicos
                .Include(h => h.Paciente)
                .Include(h => h.Medico)
                .ToListAsync();
        }

        public async Task<HistorialClinico?> ObtenerPorId(int id)
        {
            return await _db.HistorialesClinicos
                .Include(h => h.Paciente)
                .Include(h => h.Medico)
                .FirstOrDefaultAsync(h => h.id == id);
        }

        public async Task<HistorialClinico> Crear(HistorialClinico historial)
        {
            _db.HistorialesClinicos.Add(historial);
            await _db.SaveChangesAsync();
            return historial;
        }

        public async Task<HistorialClinico?> Actualizar(int id, HistorialClinico datosNuevos)
        {
            var historial = await _db.HistorialesClinicos.FindAsync(id);
            if (historial == null) return null;

            if (datosNuevos.idPaciente != 0) historial.idPaciente = datosNuevos.idPaciente;
            if (datosNuevos.idMedico != 0) historial.idMedico = datosNuevos.idMedico;
            if (!string.IsNullOrEmpty(datosNuevos.diagnostico)) historial.diagnostico = datosNuevos.diagnostico;
            if (!string.IsNullOrEmpty(datosNuevos.tratamiento)) historial.tratamiento = datosNuevos.tratamiento;
            if (datosNuevos.fechaConsulta != default) historial.fechaConsulta = datosNuevos.fechaConsulta;

            await _db.SaveChangesAsync();
            return historial;
        }

        
    }
}