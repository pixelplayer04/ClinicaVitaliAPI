using Microsoft.EntityFrameworkCore;
using ClinicaVitaliAPI.Data;
using ClinicaVitaliAPI.Models;

namespace ClinicaVitaliAPI.Services
{
    public class CitaMedicaService
    {
        private readonly AppDbContext _db;

        public CitaMedicaService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<CitaMedica>> ObtenerTodas()
        {
            return await _db.CitasMedicas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .ToListAsync();
        }

        public async Task<CitaMedica?> ObtenerPorId(int id)
        {
            return await _db.CitasMedicas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .FirstOrDefaultAsync(c => c.id == id);
        }

        public async Task<CitaMedica> Crear(CitaMedica cita)
        {
            _db.CitasMedicas.Add(cita);
            await _db.SaveChangesAsync();
            return cita;
        }

        public async Task<CitaMedica?> Actualizar(int id, CitaMedica datosNuevos)
        {
            var cita = await _db.CitasMedicas.FindAsync(id);
            if (cita == null) return null;

            if (datosNuevos.idPaciente != 0) cita.idPaciente = datosNuevos.idPaciente;
            if (datosNuevos.idMedico != 0) cita.idMedico = datosNuevos.idMedico;
            if (datosNuevos.fecha != default) cita.fecha = datosNuevos.fecha;
            if (datosNuevos.hora != default) cita.hora = datosNuevos.hora;
            if (!string.IsNullOrEmpty(datosNuevos.especialidad)) cita.especialidad = datosNuevos.especialidad;
            if (!string.IsNullOrEmpty(datosNuevos.estado)) cita.estado = datosNuevos.estado;

            await _db.SaveChangesAsync();
            return cita;
        }

        public async Task<bool> Eliminar(int id)
        {
            var cita = await _db.CitasMedicas.FindAsync(id);
            if (cita == null) return false;

            _db.CitasMedicas.Remove(cita);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}