using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;

namespace DAL.Controllers
{
    public interface IVistaGeneralController
    {
        Task<(List<VistaGeneral> items, int totalCount)> ListarPaginadoAsync(int skip, int take, string? sortProperty, string? sortOrder, string? filter);
    }
    public class VistaGeneralController : IVistaGeneralController
    {
        //Crear un objeto de para almacenar la conexión con la BD
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        //Contructor que pasa la conexión a nuestro atributo de la clase
        public VistaGeneralController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<(List<VistaGeneral>? items, int totalCount)> ListarPaginadoAsync(int skip, int take, string? sortProperty, string? sortOrder, string? filter)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            IQueryable<VistaGeneral> query = context.VistaGeneral.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter))
            {
                query = query.Where(filter);
            }

            if (!string.IsNullOrEmpty(sortProperty) && !string.IsNullOrEmpty(sortOrder))
            {
                if (sortOrder == "asc")
                    query = query.OrderBy(e => EF.Property<object>(e, sortProperty));
                else
                    query = query.OrderByDescending(e => EF.Property<object>(e, sortProperty));
            }

            int total = await query.CountAsync();

            var items = await query
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            return (items, total);
        }
    }
}
