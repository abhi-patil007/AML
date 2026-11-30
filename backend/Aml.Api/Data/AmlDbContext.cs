using Aml.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Aml.Api.Data;

public class AmlDbContext : DbContext
{
    public AmlDbContext(DbContextOptions<AmlDbContext> options) : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<AmlAlert> AmlAlerts => Set<AmlAlert>();
}