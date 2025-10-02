using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanShop.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanShop.Infrastructure.Persistence.Configurations.Auth
{
    public class UserMemberConfiguration
    {
        public void Configure(EntityTypeBuilder<UserMember> builder)
        {
            builder.ToTable("usermembers");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id)
                .HasColumnName("id");

            builder.Property(e => e.Username)
                .HasColumnName("username")
                .HasMaxLength(50);

            builder.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(80);

            builder.Property(e => e.Password)
                .HasColumnName("password")
                .HasColumnType("text");

            builder.Property(e => e.CreatedAt)
                .HasColumnName("createdAt")
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.UpdatedAt)
                .HasColumnName("updatedAt")
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAddOrUpdate();

            builder
                .HasMany(p => p.Rols)
                .WithMany(p => p.UsersMembers)
                .UsingEntity<UserMemberRol>(
                    j => j
                        .HasOne(pt => pt.Rol)
                        .WithMany(t => t.UserMemberRoles)
                        .HasForeignKey(pt => pt.RolId),
                    j => j
                        .HasOne(pt => pt.UserMembers)
                        .WithMany(p => p.UserMemberRols)
                        .HasForeignKey(pt => pt.UserMemberId),
                    j =>
                    {
                        j.HasKey(t => new { t.RolId, t.UserMemberId });
                        j.ToTable("usermembers_rols");
                    });
        }

    }
}