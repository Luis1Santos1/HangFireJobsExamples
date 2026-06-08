using HangFireJobsExamples.Models;
using Microsoft.EntityFrameworkCore;

namespace HangFireJobsExamples.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasIndex(x => x.Email)
                .IsUnique();

            entity.HasData(
                new User
                {
                    Id = 1,
                    Name = "Luis Rosa",
                    Email = "luis.rosa@teste.com",
                },
                new User
                {
                    Id = 2,
                    Name = "Matheus Rodrigues",
                    Email = "matheus@teste.com",
                },
                new User
                {
                    Id = 3,
                    Name = "Allan Ferreira",
                    Email = "allan@teste.com",
                }
            );
        });
    }
}