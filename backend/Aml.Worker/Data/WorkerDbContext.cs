using Aml.Worker.Models;
using Microsoft.EntityFrameworkCore;

namespace Aml.Worker.Data;

public class WorkerDbContext : DbContext
{
    public WorkerDbContext(DbContextOptions<WorkerDbContext> options) : base(options) { }

    public DbSet<AmlAlert> AmlAlerts => Set<AmlAlert>();
}