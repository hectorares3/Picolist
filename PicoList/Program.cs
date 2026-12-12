using Microsoft.EntityFrameworkCore;
using PicoList.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Servicios que usa la aplicación
builder.Services.AddControllers();
builder.Services.AddDbContext<PicoListContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PicoList")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. Crea la base de datos (con los datos de ejemplo) si todavía no existe
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PicoListContext>();

    // EnsureCreated devuelve true solo cuando acaba de crearla
    if (context.Database.EnsureCreated())
    {
        var archivo = Path.Combine(app.Environment.ContentRootPath, "Data", "canciones.json");
        DatosIniciales.Cargar(context, archivo);
    }
}

// 3. Swagger: página web para probar la API
app.UseSwagger();
app.UseSwaggerUI();

// 4. Frontend: entrega los archivos de la carpeta wwwroot (index.html es la portada)
app.UseDefaultFiles();
app.UseStaticFiles();

// 5. Conecta cada URL con su controlador y arranca
app.MapControllers();
app.Run();
