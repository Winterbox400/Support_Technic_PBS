using EL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DAL.Controllers
{
    public interface IFallaController
    {
        Task<List<Falla>> Lista();
        Task<Falla> Insert(Falla entidad);
        Task<bool> Update(Falla entidad);
        Task<bool> Delete(Falla entidad);
    }
    public class FallaController : IFallaController
    {
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        public FallaController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<List<Falla>> Lista()
        {
            using var dbContext = _contextFactory.CreateDbContext();
            return await dbContext.Fallas.ToListAsync();
        }
        public async Task<Falla> Insert(Falla entidad)
        {
            using var context = _contextFactory.CreateDbContext();
            entidad.Activo = true;
            context.Fallas.Add(entidad);
            await context.SaveChangesAsync();
            return entidad;
        }
        public async Task<bool> Update(Falla entidad)
        {
            using var dbContext = _contextFactory.CreateDbContext();
            var registro = await dbContext.Fallas.FindAsync(entidad.IdFalla);
            if (registro != null)
            {
                registro.NombreProblema = entidad.NombreProblema;
                registro.Activo = entidad.Activo;
                await dbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<bool> Delete(Falla entidad)
        {
            using var dbContext = _contextFactory.CreateDbContext();
            var registro = await dbContext.Fallas.FindAsync(entidad.IdFalla);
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
