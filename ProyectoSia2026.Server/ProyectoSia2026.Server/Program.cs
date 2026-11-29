using Microsoft.EntityFrameworkCore;
using ProyectoSia2026.BD;
using ProyectoSia2026.Repository.Implementaciones;
using ProyectoSia2026.Repository.Servicios;
using ProyectoSia2026.Server.Components;
using Microsoft.AspNetCore.Components;
using System.Net.Http;

var builder = WebApplication.CreateBuilder(args);
#region Configurar constructor de la aplicación y sus servicios

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("ConnSqlServer")
    ?? throw new InvalidOperationException("El string de conexión no existe.");

builder.Services.AddDbContext<AppDbContext>(options =>
                      options.UseSqlServer(connectionString));


builder.Services.AddScoped<IObrasServicio, ObrasServicio>();

builder.Services.AddScoped<IEmpresasServicio, EmpresasServicio>();

builder.Services.AddScoped<ICargoServicio, CargoServicio>();

builder.Services.AddScoped<IEmpleadoServicio, EmpleadoServicio>();




// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor()
            .AddCircuitOptions(options => { options.DetailedErrors = true; });

#endregion
// HttpClient para componentes ejecutados en Server
builder.Services.AddScoped(sp =>{ var navigationManager = sp.GetRequiredService<NavigationManager>();

    return new HttpClient
    {
        BaseAddress = new Uri(navigationManager.BaseUri)
    };
});
var app = builder.Build();
#region Construccion la aplicacion y área de middlewares

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(ProyectoSia2026.Server.Client._Imports).Assembly);

app.MapControllers();   
#endregion

app.Run();
