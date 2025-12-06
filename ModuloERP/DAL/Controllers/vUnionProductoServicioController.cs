using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controllers
{
    public interface IvUnionProductoServicioController
    {
        Task<(List<vUnionProductoServicio> items, int totalCount)> ListarPaginadoAsync(int skip, int take, string? sortProperty, string? sortOrder, string? filter);
        Task<List<vUnionProductoServicio>> BuscarPorNombreAsync(vUnionProductoServicio vUnionProductoServicio);
    }
    public class vUnionProductoServicioController : IvUnionProductoServicioController
    {
        //Crear un objeto de para almacenar la conexión con la BD
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        //Contructor que pasa la conexión a nuestro atributo de la clase
        public vUnionProductoServicioController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<(List<vUnionProductoServicio>? items, int totalCount)> ListarPaginadoAsync(int skip, int take, string? sortProperty, string? sortOrder, string? filter)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            IQueryable<vUnionProductoServicio> query = context.VUnionProductoServicios.AsNoTracking();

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
        public async Task<List<vUnionProductoServicio>> BuscarPorNombreAsync(vUnionProductoServicio vUnionProductoServicio)//Soy caballo, este metodo debería estar en VistaGeneralController
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            if (string.IsNullOrWhiteSpace(vUnionProductoServicio.Nombre))
                return new List<vUnionProductoServicio>();

            vUnionProductoServicio.Nombre = vUnionProductoServicio.Nombre.Trim();
            return await context.VUnionProductoServicios
                .Where(v => v.Nombre.Contains(vUnionProductoServicio.Nombre))
                .OrderBy(v => v.Nombre)
                .ToListAsync();
        }
    }
}
