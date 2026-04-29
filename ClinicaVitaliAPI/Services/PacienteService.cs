using Microsoft.EntityFrameworkCore;
using ClinicaVitaliAPI.Data;
using ClinicaVitaliAPI.Models;

namespace ClinicaVitaliAPI.Services
{
    public class PacienteService
    {
        private readonly AppDbContext _db;

        public PacienteService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Paciente>> ObtenerTodos()
        {
            return await _db.Pacientes.ToListAsync();
        }

        public async Task<Paciente?> ObtenerPorId(int id)
        {
            return await _db.Pacientes.FindAsync(id);
        }

        public async Task<Paciente?> ObtenerPorCedula(string cedula)
        {
            return await _db.Pacientes.FirstOrDefaultAsync(p => p.cedula == cedula);
        }

        public async Task<Paciente> Crear(Paciente paciente)
        {
            _db.Pacientes.Add(paciente);
            await _db.SaveChangesAsync();
            return paciente;
        }

        public async Task<Paciente?> Actualizar(int id, Paciente datosNuevos)
        {
            var paciente = await _db.Pacientes.FindAsync(id);
            if (paciente == null) return null;

            // solo actualizo los campos que vienen con valor
            if (!string.IsNullOrEmpty(datosNuevos.nombre)) paciente.nombre = datosNuevos.nombre;
            if (!string.IsNullOrEmpty(datosNuevos.cedula)) paciente.cedula = datosNuevos.cedula;
            if (!string.IsNullOrEmpty(datosNuevos.genero)) paciente.genero = datosNuevos.genero;
            if (!string.IsNullOrEmpty(datosNuevos.direccion)) paciente.direccion = datosNuevos.direccion;
            if (!string.IsNullOrEmpty(datosNuevos.telefono)) paciente.telefono = datosNuevos.telefono;
            if (!string.IsNullOrEmpty(datosNuevos.correo)) paciente.correo = datosNuevos.correo;
            if (!string.IsNullOrEmpty(datosNuevos.estadoClinico)) paciente.estadoClinico = datosNuevos.estadoClinico;
            if (datosNuevos.fechaNacimiento != default) paciente.fechaNacimiento = datosNuevos.fechaNacimiento;

            await _db.SaveChangesAsync();
            return paciente;
        }

        public async Task<bool> Eliminar(int id)
        {
            var paciente = await _db.Pacientes.FindAsync(id);
            if (paciente == null) return false;

            _db.Pacientes.Remove(paciente);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}