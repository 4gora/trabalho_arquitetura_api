 using Microsoft.EntityFrameworkCore;
using trabalho_api.Data;

var builder = WebApplication.CreateBuilder(args);

//MySQL
var connectionString =
    "Server=localhost;Port=3306;Database=trabalho_api_db;User=root;Password=12345678;";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
