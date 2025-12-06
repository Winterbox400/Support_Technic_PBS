using EL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DAL.Controllers
{
    public interface IOrdenTrabajoController
    {
        Task<OrdenTrabajo> Insert(OrdenTrabajo entidad);
        Task<bool> Update(OrdenTrabajo entidad);
        Task<bool> Delete(OrdenTrabajo entidad);
        Task<List<OrdenTrabajo>> Lista();
        Task GuardarFallas(int idOrden, List<FallaSeleccionable> fallas);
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
            entidad.FechaOrdenTrabajo = DateTime.Now;
            entidad.FechaRegistro = DateTime.Now;

            int ultimoConsecutivo = 0;
            if (await context.OrdenTrabajo.AnyAsync())
            {
                ultimoConsecutivo = await context.OrdenTrabajo.MaxAsync(o => o.NumeroConsecutivo);
            }

            entidad.NumeroConsecutivo = ultimoConsecutivo + 1;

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
                registro.FechaActualizacion = DateTime.Today;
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
        public async Task GuardarFallas(int idOrden, List<FallaSeleccionable> fallas)
        {
            using var dbContext = _contextFactory.CreateDbContext();
            // Primero elimina las fallas anteriores
            var existentes = dbContext.OrdenTrabajoFallas
                .Where(x => x.IdOrdenTrabajo == idOrden);

            dbContext.OrdenTrabajoFallas.RemoveRange(existentes);

            // Agrega las nuevas
            var nuevas = fallas.Select(f => new OrdenTrabajoFalla
            {
                IdOrdenTrabajo = idOrden,
                IdFalla = f.IdFalla
            });

            await dbContext.OrdenTrabajoFallas.AddRangeAsync(nuevas);
            await dbContext.SaveChangesAsync();
        }


    }
}
