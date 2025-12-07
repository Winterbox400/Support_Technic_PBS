using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controllers
{
    public interface IMarcaDispositivoController
    {
        Task<List<MarcaDispositivo>> ListaAsync();
        Task<int> InsertarAsync(MarcaDispositivo marcaDispositivo);
        Task<int> EliminarMarcaAsync(MarcaDispositivo marcaDispositivo);
        Task<List<MarcaDispositivo>> Lista();
    }
    public class MarcaDispositivoController : IMarcaDispositivoController
    {
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        public MarcaDispositivoController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<MarcaDispositivo>> ListaAsync()
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.MarcaDispositivos
                .Where(m => m.Activo)
                .OrderBy(m => m.Nombre)
                .ToListAsync();
        }
        public async Task<int> InsertarAsync(MarcaDispositivo marcaDispositivo)
        {
            marcaDispositivo.Activo = true;

            using var context = await _contextFactory.CreateDbContextAsync();
            context.MarcaDispositivos.Add(marcaDispositivo);
            await context.SaveChangesAsync();
            return marcaDispositivo.IdMarcaDispositivo;
        }

        public async Task<int> EliminarMarcaAsync(MarcaDispositivo marcaDispositivo)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var existente = await context.MarcaDispositivos.FirstOrDefaultAsync(m => m.IdMarcaDispositivo == marcaDispositivo.IdMarcaDispositivo);

            if (existente == null)//Validar Si existe el cliente
                return 0;

            marcaDispositivo.Activo = false;

            //Actualizar los campos
            existente.Activo = marcaDispositivo.Activo;

            return await context.SaveChangesAsync();
        }
        public async Task<List<MarcaDispositivo>> Lista()
        {
            using var dbContext = _contextFactory.CreateDbContext();
            return await dbContext.MarcaDispositivos.ToListAsync();
        }
    }
}
