using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<API.Data.StoreContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddCors();

var app = builder.Build();

app.UseCors(builder => 
    builder.AllowAnyHeader().AllowAnyMethod().WithOrigins("https://localhost:3000")
    );
app.MapControllers();

DbInitializer.InitDb(app);

app.Run();
