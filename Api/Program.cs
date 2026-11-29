using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BreinDbContext>(opts => opts.UseNpgsql(builder.Configuration.GetConnectionString("Db")));

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("BasicCors", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("BasicCors");
app.MapControllers();

app.Run();