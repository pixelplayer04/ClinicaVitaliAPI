using Microsoft.EntityFrameworkCore;
using ClinicaVitaliAPI.Data;
using ClinicaVitaliAPI.Models;

namespace ClinicaVitaliAPI.Services
{
    public class MedicoService
    {
        private readonly AppDbContext _db;

        public MedicoService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Medico>> ObtenerTodos()
        {
            return await _db.Medicos.ToListAsync();
        }

        public async Task<Medico?> ObtenerPorId(int id)
        {
            return await _db.Medicos.FindAsync(id);
        }

        public async Task<Medico> Crear(Medico medico)
        {
            _db.Medicos.Add(medico);
            await _db.SaveChangesAsync();
            return medico;
        }

        public async Task<Medico?> Actualizar(int id, Medico datosNuevos)
        {
            var medico = await _db.Medicos.FindAsync(id);
            if (medico == null) return null;

            if (!string.IsNullOrEmpty(datosNuevos.nombre)) medico.nombre = datosNuevos.nombre;
            if (!string.IsNullOrEmpty(datosNuevos.cedulaProfesional)) medico.cedulaProfesional = datosNuevos.cedulaProfesional;
            if (!string.IsNullOrEmpty(datosNuevos.especialidad)) medico.especialidad = datosNuevos.especialidad;
            if (!string.IsNullOrEmpty(datosNuevos.telefono)) medico.telefono = datosNuevos.telefono;
            if (!string.IsNullOrEmpty(datosNuevos.correo)) medico.correo = datosNuevos.correo;
            if (!string.IsNullOrEmpty(datosNuevos.horarioConsulta)) medico.horarioConsulta = datosNuevos.horarioConsulta;
            if (!string.IsNullOrEmpty(datosNuevos.estado)) medico.estado = datosNuevos.estado;

            await _db.SaveChangesAsync();
            return medico;
        }

        public async Task<bool> Eliminar(int id)
        {
            var medico = await _db.Medicos.FindAsync(id);
            if (medico == null) return false;

            _db.Medicos.Remove(medico);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}