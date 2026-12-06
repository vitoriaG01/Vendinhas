using Microsoft.EntityFrameworkCore;
using Vendinhas.Models;
using System;

namespace Vendinhas.Contexts
{
    public class VendinhaDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Divida> Dividas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string? connectionString = Environment.GetEnvironmentVariable("VENDINHAS_CONNECTION");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "A variável VENDINHAS_CONNECTION não foi configurada.");
            }

            optionsBuilder.UseNpgsql(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // impede CPF duplicados
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.CPF)
                .IsUnique();

            // configura relacionamento ciente e divida 
            modelBuilder.Entity<Divida>()
                .HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
