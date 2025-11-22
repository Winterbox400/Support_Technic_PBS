using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controllers
{
    //Interfaz de Clientes
    public interface IClienteController
    {
        Task<List<Clientes>> ListaAsync();
        Task InsertarAsync(Clientes clientes);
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

        //Metodo para mostrar los clientes de nuestra BD
        public async Task<List<Clientes>> ListaAsync()
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Clientes.ToListAsync();
        }
        //Metodo para Insertar un cliente
        public async Task InsertarAsync(Clientes clientes)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            context.Clientes.Add(clientes);
            await context.SaveChangesAsync();
        }
    }
}
