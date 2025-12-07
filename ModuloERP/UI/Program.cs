using DAL;
using DAL.Controllers;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Radzen;
using UI.Components;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
//CONEXIONES A BASE DE DATOS DEL PROYECTO
//Conexión con SQL Server
builder.Services.AddDbContextFactory<ModuloERPContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

#region Interfaces Entidad
//INTERFACES DE CONTROLADORES DEL PROYECTO
builder.Services.AddScoped<IClienteController, ClienteController>();//Interfaz de ClienteController
builder.Services.AddScoped<IDetallePresupuestoController, DetallePresupustoController>();//Interfaz DetallePresupuestoController
builder.Services.AddScoped<IDispositivoController, DispositivoController>();//Interfaz DispositivoController
builder.Services.AddScoped<IFallaController, FallaController>();//Interfaz FallaController
builder.Services.AddScoped<IMarcaDispositivoController, MarcaDispositivoController>();//Interfaz MarcaDispositivoController
builder.Services.AddScoped<IOrdenTrabajoController, OrdenTrabajoController>();//Interfaz OrdenTrabajoController
builder.Services.AddScoped<IOrdenTrabajoFallaController, OrdenTrabajoFallaController>();//Interfaz OrdenTrabajoFallaController
builder.Services.AddScoped<IOrdenTrabajoSolucionController, OrdenTrabajoSolucionController>();//Interfaz OrdenTrabajoSolucionController
builder.Services.AddScoped<IPresupuestoController, PresupustoController>();//Interfaz PresupustoController
builder.Services.AddScoped<IPresupuestoController, PresupustoController>();//Interfaz PresupustoController
builder.Services.AddScoped<IProductoController, ProductoController>();//Interfaz ProductoController
builder.Services.AddScoped<IRolesController, RolesController>();//Interfaz RolesController
builder.Services.AddScoped<IServicioController, ServicioController>();//Interfaz ServicioController
builder.Services.AddScoped<ISolucionController, SolucionController>();//Interfaz SolucionController
builder.Services.AddScoped<IUsuarioController, UsuarioController>();//Interfaz UsuarioController
#endregion

#region Interfaces Vistas
builder.Services.AddScoped<IVistaGeneralController, VistaGeneralController>();//Vista General para Grids
builder.Services.AddScoped<IvUnionProductoServicioController, vUnionProductoServicioController>();//Vista Productos y servicios para Grid
#endregion

//SERVICIOS PARA USO DEL SISTEMA E INTERFACES GRAFICAS
builder.Services.AddScoped<DialogService>();

builder.Services.AddScoped<Utility.ISHA256, Utility.SHA256>();
builder.Services.AddScoped<Utility.IGeneral, Utility.General>(); 
builder.Services.AddScoped<UI.IRadzenMessages, UI.RadzenMessages>();
builder.Services.AddScoped<DialogService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
