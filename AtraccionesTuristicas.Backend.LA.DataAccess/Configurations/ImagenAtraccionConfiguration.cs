using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class ImagenAtraccionConfiguration : IEntityTypeConfiguration<ImagenAtraccionEntity>
{
    public void Configure(EntityTypeBuilder<ImagenAtraccionEntity> builder)
    {
        builder.ToTable("imagen_atraccion", "dbo");

        builder.HasKey(x => new { x.img_id, x.at_id }).HasName("pk_imagen_atraccion");

        builder.Property(x => x.img_id).HasColumnName("img_id");
        builder.Property(x => x.at_id).HasColumnName("at_id");

        builder.Property(x => x.ima_es_principal)
            .HasColumnName("ima_es_principal")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.ima_orden)
            .HasColumnName("ima_orden")
            .HasDefaultValue(1)
            .IsRequired();

        builder.Property(x => x.ima_fecha_ingreso)
            .HasColumnName("ima_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.ima_usuario_ingreso)
            .HasColumnName("ima_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ima_estado)
            .HasColumnName("ima_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasCheckConstraint("ck_ima_estado", "ima_estado IN ('A','I')");
        builder.HasCheckConstraint("ck_ima_orden", "ima_orden > 0");

        builder.HasOne(x => x.imagen)
            .WithMany(x => x.imagen_atracciones)
            .HasForeignKey(x => x.img_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_ima_imagen");

        builder.HasOne(x => x.atraccion)
            .WithMany(x => x.imagen_atracciones)
            .HasForeignKey(x => x.at_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_ima_atraccion");
    }
}
