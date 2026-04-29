using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class DestinoConfiguration : IEntityTypeConfiguration<DestinoEntity>
{
    public void Configure(EntityTypeBuilder<DestinoEntity> builder)
    {
        builder.ToTable("destino", "dbo");

        builder.HasKey(x => x.des_id).HasName("pk_destino");

        builder.Property(x => x.des_id)
            .HasColumnName("des_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.des_guid)
            .HasColumnName("des_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.des_nombre)
            .HasColumnName("des_nombre")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.des_pais)
            .HasColumnName("des_pais")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.des_imagen_url)
            .HasColumnName("des_imagen_url")
            .HasMaxLength(500);

        builder.Property(x => x.des_fecha_ingreso)
            .HasColumnName("des_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.des_usuario_ingreso)
            .HasColumnName("des_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.des_ip_ingreso)
            .HasColumnName("des_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.des_fecha_mod)
            .HasColumnName("des_fecha_mod")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.des_usuario_mod)
            .HasColumnName("des_usuario_mod")
            .HasMaxLength(100);

        builder.Property(x => x.des_ip_mod)
            .HasColumnName("des_ip_mod")
            .HasMaxLength(45);

        builder.Property(x => x.des_fecha_eliminacion)
            .HasColumnName("des_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.des_usuario_eliminacion)
            .HasColumnName("des_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.des_ip_eliminacion)
            .HasColumnName("des_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.des_estado)
            .HasColumnName("des_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasIndex(x => x.des_guid)
            .IsUnique()
            .HasDatabaseName("uk_destino_guid");

        builder.HasCheckConstraint("ck_destino_estado", "des_estado IN ('A','I')");
        builder.HasCheckConstraint("ck_destino_eliminacion",
            "((des_estado = 'I' AND des_fecha_eliminacion IS NOT NULL) OR (des_estado = 'A' AND des_fecha_eliminacion IS NULL))");
    }
}