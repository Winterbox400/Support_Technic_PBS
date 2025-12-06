using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controllers
{
    public interface IOrdenTrabajoFallaController
    {
        Task InsertarFallas(int IdOrdenTrabajo, List<int> IdsFallasSeleccionadas);
    }
    public class OrdenTrabajoFallaController : IOrdenTrabajoFallaController
    {
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        public OrdenTrabajoFallaController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task InsertarFallas(int IdOrdenTrabajo, List<int> IdsFallasSeleccionadas)
        {
            using var dbContext = _contextFactory.CreateDbContext();

            var fallasExistentes = dbContext.OrdenTrabajoFallas
                .Where(otf => otf.IdOrdenTrabajo == IdOrdenTrabajo);

            dbContext.OrdenTrabajoFallas.RemoveRange(fallasExistentes);
            await dbContext.SaveChangesAsync();

            var nuevasFallas = IdsFallasSeleccionadas.Select(idFalla => new OrdenTrabajoFalla
            {
                IdOrdenTrabajo = IdOrdenTrabajo,
                IdFalla = idFalla
            }).ToList();

            await dbContext.OrdenTrabajoFallas.AddRangeAsync(nuevasFallas);
            await dbContext.SaveChangesAsync();
        }
    }
}
