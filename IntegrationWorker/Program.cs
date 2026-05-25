using IntegrationWorker;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Shared.Data;

var builder = Host.CreateApplicationBuilder(args);
// builder.Services.AddHostedService<Worker>();

// SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LocalData")));

// Quartz
builder.Services.AddQuartz(q =>
    q.UseMicrosoftDependencyInjectionJobFactory());


builder.Services.AddTransient<SendJob>();
// builder.Services.AddWindowsService();

builder.Services.AddHostedService<SchedulerService>();

var host = builder.Build();

// Migration Database
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

await host.RunAsync();
