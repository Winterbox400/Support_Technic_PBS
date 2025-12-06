using EL.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Controllers
{
    public interface IDispositivoController
    {
        Task<List<Dispositivo>> Lista();
        Task<List<DispositivoSP>> ListaLinked(int? IdMarca);
    }
    public class DispositivoController : IDispositivoController
    {
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        public DispositivoController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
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
