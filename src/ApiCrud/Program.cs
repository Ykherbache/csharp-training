using Microsoft.EntityFrameworkCore;

using ApiCrud.Data;
using ApiCrud.Services;

var builder = WebApplication.CreateBuilder(args);


// ===== 1. AJOUTER LES SERVICES =====
// DbContext avec SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Enregistrer le service (Injection de dépendance)
builder.Services.AddScoped<EmployeService>();

// Ajouter les contrôleurs
builder.Services.AddControllers();

// Swagger (documentation interactive)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (autoriser les requêtes cross-origin)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
