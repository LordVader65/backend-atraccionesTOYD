using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class ImagenConfiguration : IEntityTypeConfiguration<ImagenEntity>
{
    public void Configure(EntityTypeBuilder<ImagenEntity> builder)
    {
        builder.ToTable("imagen", "dbo");

        builder.HasKey(x => x.img_id).HasName("pk_imagen");

        builder.Property(x => x.img_id)
            .HasColumnName("img_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.img_guid)
            .HasColumnName("img_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.img_url)
            .HasColumnName("img_url")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.img_descripcion)
            .HasColumnName("img_descripcion")
            .HasMaxLength(200);

        builder.Property(x => x.img_fecha_ingreso)
            .HasColumnName("img_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.img_usuario_ingreso)
            .HasColumnName("img_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.img_ip_ingreso)
            .HasColumnName("img_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.img_fecha_eliminacion)
            .HasColumnName("img_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.img_usuario_eliminacion)
            .HasColumnName("img_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.img_ip_eliminacion)
            .HasColumnName("img_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.img_estado)
            .HasColumnName("img_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasIndex(x => x.img_guid)
            .IsUnique()
            .HasDatabaseName("uk_imagen_guid");

        builder.HasCheckConstraint("ck_imagen_estado", "img_estado IN ('A','I')");
        builder.HasCheckConstraint("ck_imagen_eliminacion",
            "((img_estado = 'I' AND img_fecha_eliminacion IS NOT NULL) OR (img_estado = 'A' AND img_fecha_eliminacion IS NULL))");
    }
}