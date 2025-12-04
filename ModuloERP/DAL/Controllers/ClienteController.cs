using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAL.Controllers
{
    //Interfaz de Clientes
    public interface IClienteController
    {
        Task<List<Clientes>> ListaAsync();
        Task<int> InsertarAsync(Clientes clientes);
        Task<int> EditarCliente(Clientes clientes);
        Task<int> EliminarCliente(Clientes clientes);
        Task<Clientes?> ObtenerPorIdAsync(int id);
        Task<(List<Clientes> items, int totalCount)> ListarPaginadoAsync(int skip, int take, string? sortProperty, string? sortOrder);
        Task<List<Clientes>> BuscarPorNombreAsync(Clientes clientes);
    }

    //Clase para control de datos de la tabla Clientes
    public class ClienteController : IClienteController
    {
        //Crear un objeto de para almacenar la conexión con la BD
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        //Contructor que pasa la conexión a nuestro atributo de la clase
        public ClienteController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<List<Clientes>> ListaAsync()
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Clientes
                .Where(m => m.Activo)
                .OrderBy(m => m.Nombre)
                .ToListAsync();
        }
        public async Task<int> InsertarAsync(Clientes clientes)
        {
            clientes.FechaRegistro = DateTime.Now;
            clientes.Activo = true;

            using var context = await _contextFactory.CreateDbContextAsync();
            context.Clientes.Add(clientes);
            await context.SaveChangesAsync();
            return clientes.IdCliente;
        }
        public async Task<int> EditarCliente(Clientes clientes)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var existente = await context.Clientes.FirstOrDefaultAsync(c => c.IdCliente == clientes.IdCliente);

            if (existente == null)//Validar Si existe el cliente
                return 0;

            clientes.FechaActualizacion = DateTime.Now;

            //Actualizar los campos
            existente.Nombre = clientes.Nombre;
            existente.Telefono = clientes.Telefono;
            existente.Correo = clientes.Correo;
            existente.Direccion = clientes.Direccion;
            existente.IdUsuarioActualiza = clientes.IdUsuarioActualiza;
            existente.FechaActualizacion = clientes.FechaActualizacion;

            return await context.SaveChangesAsync();
        }
        public async Task<int> EliminarCliente(Clientes clientes)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var existente = await context.Clientes.FirstOrDefaultAsync(c => c.IdCliente == clientes.IdCliente);

            if (existente == null)//Validar Si existe el cliente
                return 0;

            clientes.FechaActualizacion = DateTime.Now;
            clientes.Activo = false;

            //Actualizar los campos
            existente.IdUsuarioActualiza = clientes.IdUsuarioActualiza;
            existente.FechaActualizacion = clientes.FechaActualizacion;
            existente.Activo = clientes.Activo;

            return await context.SaveChangesAsync();
        }
        public async Task<Clientes?> ObtenerPorIdAsync(int id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Clientes.FirstOrDefaultAsync(c => c.IdCliente == id);
        }
        public async Task<(List<Clientes> items, int totalCount)> ListarPaginadoAsync(int skip, int take, string? sortProperty, string? sortOrder)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var query = context.Clientes.AsNoTracking().Where(c => c.Activo);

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
        public async Task<List<Clientes>> BuscarPorNombreAsync(Clientes clientes)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            if (string.IsNullOrWhiteSpace(clientes.Nombre))
                return new List<Clientes>();

            clientes.Nombre = clientes.Nombre.Trim();
            return await context.Clientes
                .Where(c => c.Nombre.Contains(clientes.Nombre) && c.Activo)
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }
    }
}
