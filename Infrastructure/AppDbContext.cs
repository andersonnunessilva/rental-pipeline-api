using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<RentalProposal> Proposals => Set<RentalProposal>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}