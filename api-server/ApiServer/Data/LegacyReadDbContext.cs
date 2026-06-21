using Microsoft.EntityFrameworkCore;
using ApiServer.Models;

namespace ApiServer.Data;

public class LegacyReadDbContext(DbContextOptions<LegacyReadDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
}
