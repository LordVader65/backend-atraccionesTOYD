using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<RolEntity>
{
    public void Configure(EntityTypeBuilder<RolEntity> builder)
    {
        builder.ToTable("roles", "dbo");

        builder.HasKey(x => x.rol_id).HasName("pk_roles");

        builder.Property(x => x.rol_id)
            .HasColumnName("rol_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.rol_guid)
            .HasColumnName("rol_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.rol_codigo)
            .HasColumnName("rol_codigo")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.rol_descripcion)
            .HasColumnName("rol_descripcion")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.rol_fecha_ingreso)
            .HasColumnName("rol_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.rol_usuario_ingreso)
            .HasColumnName("rol_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.rol_ip_ingreso)
            .HasColumnName("rol_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.rol_fecha_eliminacion)
            .HasColumnName("rol_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.rol_usuario_eliminacion)
            .HasColumnName("rol_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.rol_ip_eliminacion)
            .HasColumnName("rol_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.rol_estado)
            .HasColumnName("rol_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasIndex(x => x.rol_guid)
            .IsUnique()
            .HasDatabaseName("uk_roles_guid");

        builder.HasIndex(x => x.rol_codigo)
            .IsUnique()
            .HasDatabaseName("uk_roles_codigo");

        builder.HasCheckConstraint("ck_roles_estado", "rol_estado IN ('A','I')");
        builder.HasCheckConstraint("ck_roles_eliminacion",
            "((rol_estado = 'I' AND rol_fecha_eliminacion IS NOT NULL) OR (rol_estado = 'A' AND rol_fecha_eliminacion IS NULL))");
    }
}
