using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using System.Text;
using TaskManager.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. CONFIGURACIÓN DE SERVICIOS
// ==========================================

// A. Base de Datos
builder.Services.AddDbContext<TaskManagerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- ACTUALIZADO: CONFIGURACIÓN DE CORS PARA CUALQUIER ORIGEN ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()   // Permite cualquier IP o dominio
              .AllowAnyMethod()   // Permite GET, POST, PUT, DELETE, etc.
              .AllowAnyHeader();  // Permite cualquier encabezado (incluyendo Authorization para JWT)
    });
});
// --------------------------------------------------

// Configurar JWT
var jwtKey = builder.Configuration["Jwt:Key"];
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(config => {
    config.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(config => {
    config.RequireHttpsMetadata = false;
    config.SaveToken = true;
    config.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(keyBytes),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// B. Controladores
builder.Services.AddControllers();

// C. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==========================================
// 2. CONSTRUCCIÓN DE LA APP
// ==========================================
var app = builder.Build();

// ==========================================
// 3. PIPELINE DE PETICIONES HTTP
// ==========================================

// --- ACTUALIZADO: SWAGGER SIEMPRE ACTIVO ---
// Eliminamos el 'if (app.Environment.IsDevelopment())' para que funcione en la Raspberry Pi
app.UseSwagger();
app.UseSwaggerUI(c => {
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskManager API v1");
    c.RoutePrefix = "swagger"; // Esto hace que Swagger esté en http://tu-ip/swagger
});


app.UseHttpsRedirection();

// --- ACTUALIZADO: USAR CORS (Cualquier origen) ---
app.UseCors("PermitirTodo");
// ------------------------------------------------

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();