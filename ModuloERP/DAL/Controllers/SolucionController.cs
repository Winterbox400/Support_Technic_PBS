using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace DAL.Controllers
{
    public interface ISolucionController
    {
        Task<List<Solucione>> Lista();
        Task<Solucione> Insert(Solucione entidad);
        Task<bool> Update(Solucione entidad);
        Task<bool> Delete(Solucione entidad);
    }
    public class SolucionController : ISolucionController
    {
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        public SolucionController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<List<Solucione>> Lista()
        {
            using var dbContext = _contextFactory.CreateDbContext();
            return await dbContext.Soluciones.ToListAsync();
        }
        public async Task<Solucione> Insert(Solucione entidad)
        {
            using var context = _contextFactory.CreateDbContext();
            entidad.Activo = true;
            context.Soluciones.Add(entidad);
            await context.SaveChangesAsync();
            return entidad;
        }
        public async Task<bool> Update(Solucione entidad)
        {
            using var dbContext = _contextFactory.CreateDbContext();
            var registro = await dbContext.Soluciones.FindAsync(entidad.IdSolucion);
            if (registro != null)
            {
                registro.NombreSolucion = entidad.NombreSolucion;
                registro.Activo = entidad.Activo;
                await dbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<bool> Delete(Solucione entidad)
        {
            using var dbContext = _contextFactory.CreateDbContext();
            var registro = await dbContext.Soluciones.FindAsync(entidad.IdSolucion);
            if (registro != null)
            {
                registro.Activo = false;
                await dbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
