using Lab11_NadiaTorres.API.Configuration;
using Lab11_NadiaTorres.Application.Configuration;
using Lab11_NadiaTorres.Application.MappersProfile;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddApplicationService(configuration:builder.Configuration);
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddControllers();

builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssemblies(typeof(ApplicationAssemblyMarker).Assembly
));

builder.Services.AddCustomSwagger(); // si usas la extensión anterior

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Lab10-NadiaTorres API v1");
        c.InjectJavascript("/swagger-custom.js"); // inyecta el script que normaliza 'Bearer Bearer'
    });
}

// Asegúrate de tener app.UseStaticFiles() para servir wwwroot
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();