using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controllers
{
    public interface IDispositivoController
    {
        Task<int> InsertarAsync(Dispositivo dispositivo);
        Task<int> EditarDispositivo(Dispositivo dispositivo);
        Task<int> EliminarDispositivo(Dispositivo dispositivo);
        Task<Dispositivo?> ObtenerPorIdAsync(int? id);
        Task<List<VistaGeneral>> BuscarPorNombreAsync(VistaGeneral vistaGeneral);
        Task<List<Dispositivo>> Lista();
        Task<List<DispositivoSP>> ListaLinked(int? IdMarca);
    }
    public class DispositivoController : IDispositivoController
    {
        //Crear un objeto de para almacenar la conexión con la BD
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        //Contructor que pasa la conexión a nuestro atributo de la clase
        public DispositivoController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<int> InsertarAsync(Dispositivo dispositivo)
        {
            dispositivo.FechaRegistro = DateTime.Now;
            dispositivo.Activo = true;

            using var context = await _contextFactory.CreateDbContextAsync();
            context.Dispositivos.Add(dispositivo);
            await context.SaveChangesAsync();
            return dispositivo.IdDispositivo;
        }
        public async Task<int> EditarDispositivo(Dispositivo dispositivo)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var existente = await context.Dispositivos.FirstOrDefaultAsync(d => d.IdDispositivo == dispositivo.IdDispositivo);

            if (existente == null)
                return 0;

            dispositivo.FechaActualizacion = DateTime.Now;

            //Actualizar los campos
            existente.Modelo = dispositivo.Modelo;
            existente.Especificaciones = dispositivo.Especificaciones;
            existente.NumeroSerie = dispositivo.NumeroSerie;
            existente.Garantia = dispositivo.Garantia;
            existente.Observacion = dispositivo.Observacion;
            existente.IdCliente = dispositivo.IdCliente;
            existente.IdMarcaDispositivo = dispositivo.IdMarcaDispositivo;
            existente.IdUsuarioActualiza = dispositivo.IdUsuarioActualiza;
            existente.FechaActualizacion = dispositivo.FechaActualizacion;

            return await context.SaveChangesAsync();
        }
        public async Task<int> EliminarDispositivo(Dispositivo dispositivo)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var existente = await context.Dispositivos.FirstOrDefaultAsync(d => d.IdDispositivo == dispositivo.IdDispositivo);

            if (existente == null)//Validar Si existe el cliente
                return 0;

            dispositivo.FechaActualizacion = DateTime.Now;
            dispositivo.Activo = false;

            //Actualizar los campos
            existente.IdUsuarioActualiza = dispositivo.IdUsuarioActualiza;
            existente.FechaActualizacion = dispositivo.FechaActualizacion;
            existente.Activo = dispositivo.Activo;

            return await context.SaveChangesAsync();
        }
        public async Task<Dispositivo?> ObtenerPorIdAsync(int? id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Dispositivos.FirstOrDefaultAsync(d => d.IdDispositivo == id);
        }
        public async Task<List<VistaGeneral>> BuscarPorNombreAsync(VistaGeneral vistaGeneral)//Soy caballo, este metodo debería estar en VistaGeneralController
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            if (string.IsNullOrWhiteSpace(vistaGeneral.Cliente))
                return new List<VistaGeneral>();

            vistaGeneral.Cliente = vistaGeneral.Cliente.Trim();
            return await context.VistaGeneral
                .Where(c => c.Cliente.Contains(vistaGeneral.Cliente))
                .OrderBy(c => c.Cliente)
                .ToListAsync();
        }
        public async Task<List<Dispositivo>> Lista()
        {
            using var dbContext = _contextFactory.CreateDbContext();
            return await dbContext.Dispositivos.ToListAsync();
        }
        public async Task<List<DispositivoSP>> ListaLinked(int? IdMarca)
        {
            using var dbContext = _contextFactory.CreateDbContext();
            return await dbContext.DispositivoSP
                .FromSqlInterpolated($"EXEC sp_GetDispositivo @IdMarca= {IdMarca}")
                .ToListAsync();
        }
    }
}
