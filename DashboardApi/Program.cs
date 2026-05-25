using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Enums;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// builder.Services.AddEndpointsApiExplorer();

// SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LocalData")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

app.MapGet("/api/v1/jobs", async (AppDbContext db) => await db.Jobs.ToListAsync());
app.MapPost("/api/v1/jobs", async (AppDbContext db) =>
{
    // Test
    var job = new JobDefinition
    {
        Name = "Send Customer",
        Enabled = true,
        CronExpression = "0/30 * * * * ?",
        Status = JobStatus.Idle
    };

    db.Jobs.Add(job);

    await db.SaveChangesAsync();

    return Results.Ok(job);
});

app.Run();
