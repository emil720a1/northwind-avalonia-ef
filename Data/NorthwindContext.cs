using Microsoft.EntityFrameworkCore;
using NorthwindEfDesktop.Models;

namespace NorthwindEfDesktop.Data;

public class NorthwindContext : DbContext
{
    public NorthwindContext(DbContextOptions<NorthwindContext> options)
        : base(options)
    {
    }

    public DbSet<Customers> Customers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customers>(entity =>
        {
            entity.ToTable("customers");

            entity.HasKey(c => c.CustomerId);

            entity.Property(customer => customer.CustomerId)
                .HasColumnName("CustomerID")
                .HasMaxLength(5);

            entity.Property(customer => customer.CompanyName)
                .HasColumnName("CompanyName")
                .HasMaxLength(40)
                .IsRequired();

            entity.Property(customer => customer.Country)
                .HasColumnName("Country")
                .HasMaxLength(15);
        });
    }
}