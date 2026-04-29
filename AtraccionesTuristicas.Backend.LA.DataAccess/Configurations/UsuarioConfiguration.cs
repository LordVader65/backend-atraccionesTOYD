using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<UsuarioEntity>
{
    public void Configure(EntityTypeBuilder<UsuarioEntity> builder)
    {
        builder.ToTable("usuario", "dbo");

        builder.HasKey(x => x.usu_id).HasName("pk_usuario");

        builder.Property(x => x.usu_id)
            .HasColumnName("usu_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.usu_guid)
            .HasColumnName("usu_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.usu_login)
            .HasColumnName("usu_login")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.usu_password_hash)
            .HasColumnName("usu_password_hash")
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.usu_fecha_registro)
            .HasColumnName("usu_fecha_registro")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.usu_usuario_registro)
            .HasColumnName("usu_usuario_registro")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.usu_ip_registro)
            .HasColumnName("usu_ip_registro")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.usu_fecha_mod)
            .HasColumnName("usu_fecha_mod")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.usu_usuario_mod)
            .HasColumnName("usu_usuario_mod")
            .HasMaxLength(100);

        builder.Property(x => x.usu_ip_mod)
            .HasColumnName("usu_ip_mod")
            .HasMaxLength(45);

        builder.Property(x => x.usu_fecha_eliminacion)
            .HasColumnName("usu_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.usu_usuario_eliminacion)
            .HasColumnName("usu_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.usu_ip_eliminacion)
            .HasColumnName("usu_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.usu_estado)
            .HasColumnName("usu_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasIndex(x => x.usu_guid)
            .IsUnique()
            .HasDatabaseName("uk_usuario_guid");

        builder.HasIndex(x => x.usu_login)
            .IsUnique()
            .HasDatabaseName("uk_usuario_login");

        builder.HasCheckConstraint("ck_usuario_estado", "usu_estado IN ('A','I','B')");
        builder.HasCheckConstraint("ck_usuario_eliminacion",
            "((usu_estado = 'I' AND usu_fecha_eliminacion IS NOT NULL) OR (usu_estado = 'A' AND usu_fecha_eliminacion IS NULL))");
    }
}