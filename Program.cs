using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using ReparacionVehiculos.JWT;
using ReparacionVehiculos.Mappers;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Profiles;
using ReparacionVehiculos.Services;
using ReparacionVehiculos.Services.Implementations;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ================== JWT ==================
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// ================== CORS ==================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev",
        policy => policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// ================== Controllers & Swagger ==================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Reparacion Vehiculos",
        Version = "v1"
    });

    // 🔑 Configuración de JWT en Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingrese el token JWT en el formato: Bearer {token}"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddSingleton<Encrypt>();

// ================== DbContext ==================
builder.Services.AddDbContext<PruebaTecnicaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConectionAutos")));
builder.Services.AddScoped<TokenReparacionVehiculos>();

// ================== AutoMapper ==================
builder.Services.AddAutoMapper(config =>
{
    config.AddProfile<UsuarioProfile>();
    config.AddProfile<FacturaProfile>();
    config.AddProfile<RepuestoProfile>();
    config.AddProfile<RepuestosServicioProfile>();
    config.AddProfile<ServicioProfile>();
    config.AddProfile<FotosServicioProfile>();
    config.AddProfile<ClienteProfile>();
    config.AddProfile<VehiculoProfile>();
});

// ================== Services ==================
builder.Services.AddTransient<IAuthService, AuthService>();
builder.Services.AddTransient<IUsuarioService, UsuarioService>();
builder.Services.AddTransient<IClienteService, ClienteService>();
builder.Services.AddTransient<IFacturaService, FacturaService>();
builder.Services.AddTransient<IFotosServicioService, FotosServicioService>();
builder.Services.AddTransient<IRepuestoService, RepuestoService>();
builder.Services.AddTransient<IRepuestosServicioService, RepuestosServicioService>();
builder.Services.AddTransient<IServicioService, ServicioService>();
builder.Services.AddTransient<IVehiculoService, VehiculoService>();

var app = builder.Build();

// ================== Middleware ==================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularDev");

app.UseAuthentication();
app.UseAuthorization();    

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "Uploads")),
    RequestPath = "/Uploads"
});

app.MapControllers();

app.Run();
