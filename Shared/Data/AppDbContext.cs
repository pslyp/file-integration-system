using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace Shared.Data;

public class AppDbContext : DbContext
{
    public DbSet<JobDefinition> Jobs => Set<JobDefinition>();
    public DbSet<JobStep> JobSteps => Set<JobStep>();
    public AppDbContext(DbContextOptions options) : base(options) { }
}