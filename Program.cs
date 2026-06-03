using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Swagger configurations
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// .NET 9 me static files mapping ke liye yeh zaroori hai
app.UseStaticFiles();

// Configure the HTTP request pipeline.
app.UseSwagger(); // Swagger JSON generate karne ke liye
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Expense Tracker API v1");
    c.RoutePrefix = "swagger"; // Is se routing root /swagger banti hai
});

app.UseHttpsRedirection();

app.UseRouting(); // Explicit routing taake controllers pehle map hon

app.UseAuthorization();

app.MapControllers();

app.Run();