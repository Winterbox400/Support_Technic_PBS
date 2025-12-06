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
        Task<List<MarcaDispositivo>> Lista();
    }
    public class MarcaDispositivoController : IMarcaDispositivoController
    {
        private readonly IDbContextFactory<ModuloERPContext> _contextFactory;

        public MarcaDispositivoController(IDbContextFactory<ModuloERPContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<List<MarcaDispositivo>> Lista()
        {
            using var dbContext = _contextFactory.CreateDbContext();
            return await dbContext.MarcaDispositivos.ToListAsync();
        }
    }
}
