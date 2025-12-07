using System;
using System.Collections.Generic;
using EL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace DAL;
//ORM_EntityFramwork
public partial class ModuloERPContext : DbContext
{
    public ModuloERPContext(DbContextOptions<ModuloERPContext> options) : base(options) { }
    #region Tablas
        public DbSet<Clientes> Clientes { get; set; }
        public virtual DbSet<DetallePresupuesto> DetallePresupuestos { get; set; }
        public virtual DbSet<Dispositivo> Dispositivos { get; set; }
        public virtual DbSet<Falla> Fallas { get; set; }
        public virtual DbSet<MarcaDispositivo> MarcaDispositivos { get; set; }
        public virtual DbSet<OrdenTrabajo> OrdenTrabajo { get; set; }
        public virtual DbSet<OrdenTrabajoFalla> OrdenTrabajoFallas { get; set; }
        public virtual DbSet<OrdenTrabajoSolucione> OrdenTrabajoSoluciones { get; set; }
        public virtual DbSet<Presupuesto> Presupuestos { get; set; }
        public virtual DbSet<Producto> Productos { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Servicio> Servicios { get; set; }
        public virtual DbSet<Solucione> Soluciones { get; set; }
        public virtual DbSet<Usuario> Usuarios { get; set; }
    #endregion

    #region Vista
        public virtual DbSet<VistaGeneral> VistaGeneral { get; set; }
        public virtual DbSet<vUnionProductoServicio> VUnionProductoServicios { get; set; }
    #endregion

    #region StoreProcedure
        public virtual DbSet<DispositivoSP> DispositivoSP { get; set; }
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        base.OnModelCreating(modelBuilder);
    }

}

//Server=.;Database=dbModuloERP;User Id=sa;Password=1234;TrustServerCertificate=True;