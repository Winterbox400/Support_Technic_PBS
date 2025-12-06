using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controllers
{
    public interface IProductoController
    {
        Task<int> InsertarAsync(Producto producto, int Ganancia);
        Task<int> EditarProducto(Producto producto, int Ganancia);
        Task<int> EliminarProducto(Producto producto);
        Task<Producto?> ObtenerPorIdAsync(int? id);
    }
    public class ProductoController : IProductoController
    {
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;
        public ProductoController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<int> InsertarAsync(Producto producto, int Ganancia)
        {
            producto.FechaRegistro = DateTime.Now;
            producto.Activo = true;
            producto.PrecioVenta = await CalcularGanancia(producto.PrecioCompra, Ganancia);

            using var context = await _contextFactory.CreateDbContextAsync();
            context.Productos.Add(producto);
            await context.SaveChangesAsync();

            producto.CodigoProducto = $"PRD-{producto.IdProducto:00000}";

            context.Entry(producto).Property(p => p.CodigoProducto).IsModified = true;
            await context.SaveChangesAsync();

            return producto.IdProducto;
        }
        public async Task<int> EditarProducto(Producto producto, int Ganancia)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var existente = await context.Productos.FirstOrDefaultAsync(p => p.IdProducto == producto.IdProducto);

            if (existente == null)
                return 0;

            producto.FechaActualizacion = DateTime.Now;
            producto.PrecioVenta = await CalcularGanancia(producto.PrecioCompra, Ganancia);

            //Actualizar los campos
            existente.Nombre = producto.Nombre;
            existente.PrecioCompra = producto.PrecioCompra;
            existente.PrecioVenta = producto.PrecioVenta;
            existente.IdUsuarioActualiza = producto.IdUsuarioActualiza;
            existente.FechaActualizacion = producto.FechaActualizacion;

            return await context.SaveChangesAsync();
        }
        public async Task<decimal> CalcularGanancia(decimal valorBase, int plusvalia)
        {
            decimal porcentajeGanancia = (plusvalia / 100m);
            decimal result = valorBase + (valorBase * porcentajeGanancia);
            return result;
        }
        public async Task<int> EliminarProducto(Producto producto)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var existente = await context.Productos.FirstOrDefaultAsync(p => p.IdProducto == producto.IdProducto);

            if (existente == null)//Validar Si existe el cliente
                return 0;

            producto.FechaActualizacion = DateTime.Now;
            producto.Activo = false;

            //Actualizar los campos
            existente.IdUsuarioActualiza = producto.IdUsuarioActualiza;
            existente.FechaActualizacion = producto.FechaActualizacion;
            existente.Activo = producto.Activo;

            return await context.SaveChangesAsync();
        }
        public async Task<Producto?> ObtenerPorIdAsync(int? id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Productos.FirstOrDefaultAsync(p => p.IdProducto == id);
        }
    }
}
