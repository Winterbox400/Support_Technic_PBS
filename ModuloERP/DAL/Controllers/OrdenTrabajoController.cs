using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controllers
{
    public interface IOrdenTrabajoController
    {
        Task<OrdenTrabajo> Insert(OrdenTrabajo entidad);
        Task<bool> Update(OrdenTrabajo entidad);
        Task<bool> Delete(OrdenTrabajo entidad);
        Task<List<OrdenTrabajo>> Lista();
    }
    public class OrdenTrabajoController : IOrdenTrabajoController
    {
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        public OrdenTrabajoController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }


        public async Task<OrdenTrabajo> Insert(OrdenTrabajo entidad)
        {
            using var context = _contextFactory.CreateDbContext();
            entidad.Activo = true;
            entidad.FechaRegistro = DateTime.Now;
            context.OrdenTrabajo.Add(entidad);
            await context.SaveChangesAsync();
            return entidad;
        }

        public async Task<bool> Update(OrdenTrabajo entidad)
        {
            using var dbContext = _contextFactory.CreateDbContext();
            var registro = await dbContext.OrdenTrabajo.FindAsync(entidad.IdOrdenTrabajo);
            if (registro != null)
            {
                registro.IdOrdenTrabajo = entidad.IdOrdenTrabajo;
                registro.NumeroConsecutivo = entidad.NumeroConsecutivo;
                registro.IdDispositivo = entidad.IdDispositivo;
                registro.IdUsuario = entidad.IdUsuario;
                registro.FechaRecibido = entidad.FechaRecibido;
                registro.FechaOrdenTrabajo = entidad.FechaOrdenTrabajo;
                registro.RestaurarDispositivo = entidad.RestaurarDispositivo;
                registro.Observaciones = entidad.Observaciones;
                registro.Activo = entidad.Activo;
                registro.IdUsuarioRegistra = entidad.IdUsuarioRegistra;
                registro.FechaRegistro = entidad.FechaRegistro;
                registro.IdUsuarioActualiza = entidad.IdUsuarioActualiza;
                registro.FechaActualizacion = DateTime.Now;
                await dbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<bool> Delete(OrdenTrabajo entidad)
        {
            using var dbContext = _contextFactory.CreateDbContext();
            var registro = await dbContext.OrdenTrabajo.FindAsync(entidad.IdOrdenTrabajo);
            if (registro != null)
            {
                registro.Activo = false;
                registro.IdUsuarioActualiza = entidad.IdUsuarioActualiza;
                registro.FechaActualizacion = DateTime.Now;
                await dbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<List<OrdenTrabajo>> Lista()
        {
            using var dbContext = _contextFactory.CreateDbContext();
            return await dbContext.OrdenTrabajo.ToListAsync();
        }
    }
}
