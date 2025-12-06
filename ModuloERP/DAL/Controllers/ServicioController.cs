using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controllers
{
    public interface IServicioController
    {
        Task<int> InsertarAsync(Servicio servicio);
        Task<int> EditarServicio(Servicio servicio);
        Task<int> EliminarServicio(Servicio servicio);
        Task<Servicio?> ObtenerPorIdAsync(int? id);
    }
    public class ServicioController : IServicioController
    {
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;
        public ServicioController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<int> InsertarAsync(Servicio servicio)
        {
            servicio.FechaRegistro = DateTime.Now;
            servicio.Activo = true;

            using var context = await _contextFactory.CreateDbContextAsync();
            context.Servicios.Add(servicio);
            await context.SaveChangesAsync();

            servicio.CodigoServicio = $"SERV-{servicio.IdServicio:00000}";

            context.Entry(servicio).Property(s => s.CodigoServicio).IsModified = true;
            await context.SaveChangesAsync();

            return servicio.IdServicio;
        }
        public async Task<int> EditarServicio(Servicio servicio)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var existente = await context.Servicios.FirstOrDefaultAsync(s => s.IdServicio == servicio.IdServicio);

            if (existente == null)
                return 0;

            servicio.FechaActualizacion= DateTime.Now;

            //Actualizar los campos
            existente.Nombre = servicio.Nombre;
            existente.Precio = servicio.Precio;
            existente.Duracion = servicio.Duracion;
            existente.IdUsuarioActualiza = servicio.IdUsuarioActualiza;
            existente.FechaActualizacion = servicio.FechaActualizacion;

            return await context.SaveChangesAsync();
        }
        public async Task<int> EliminarServicio(Servicio servicio)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var existente = await context.Servicios.FirstOrDefaultAsync(s => s.IdServicio == servicio.IdServicio);

            if (existente == null)//Validar Si existe el cliente
                return 0;

            servicio.FechaActualizacion = DateTime.Now;
            servicio.Activo = false;

            //Actualizar los campos
            existente.IdUsuarioActualiza = servicio.IdUsuarioActualiza;
            existente.FechaActualizacion = servicio.FechaActualizacion;
            existente.Activo = servicio.Activo;

            return await context.SaveChangesAsync();
        }
        public async Task<Servicio?> ObtenerPorIdAsync(int? id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Servicios.FirstOrDefaultAsync(s => s.IdServicio == id);
        }
    }
}
