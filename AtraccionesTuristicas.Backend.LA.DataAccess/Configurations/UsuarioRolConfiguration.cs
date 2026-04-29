using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRolEntity>
{
    public void Configure(EntityTypeBuilder<UsuarioRolEntity> builder)
    {
        builder.ToTable("usuarioxroles", "dbo");

        builder.HasKey(x => x.usu_rol_id).HasName("pk_usuarioxroles");

        builder.Property(x => x.usu_rol_id)
            .HasColumnName("usu_rol_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.usu_id)
            .HasColumnName("usu_id")
            .IsRequired();

        builder.Property(x => x.rol_id)
            .HasColumnName("rol_id")
            .IsRequired();

        builder.Property(x => x.usu_rol_estado)
            .HasColumnName("usu_rol_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.Property(x => x.usu_rol_usuario_ing)
            .HasColumnName("usu_rol_usuario_ing")
            .HasColumnType("varchar(100)")
            .IsRequired();

        builder.HasIndex(x => new { x.usu_id, x.rol_id })
            .IsUnique()
            .HasDatabaseName("uk_usuarioxroles_par");

        builder.HasCheckConstraint("ck_usuarioxroles_estado", "usu_rol_estado IN ('A','I')");

        builder.HasOne(x => x.usuario)
            .WithMany(x => x.usuario_roles)
            .HasForeignKey(x => x.usu_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_usuarioxroles_usuario");

        builder.HasOne(x => x.rol)
            .WithMany(x => x.usuario_roles)
            .HasForeignKey(x => x.rol_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_usuarioxroles_rol");
    }
}