using System;
using CleanShop.Domain.Entities;
using CleanShop.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;

namespace CleanShop.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Rol> Rols => Set<Rol>();
    //public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<UserMember> UserMembers => Set<UserMember>();
    public DbSet<UserMemberRol> UserMemberRols => Set<UserMemberRol>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
