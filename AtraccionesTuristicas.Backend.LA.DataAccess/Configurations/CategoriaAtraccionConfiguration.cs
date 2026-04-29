using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class CategoriaAtraccionConfiguration : IEntityTypeConfiguration<CategoriaAtraccionEntity>
{
    public void Configure(EntityTypeBuilder<CategoriaAtraccionEntity> builder)
    {
        builder.ToTable("categoria_atraccion", "dbo");

        builder.HasKey(x => new { x.cat_id, x.at_id }).HasName("pk_categoria_atraccion");

        builder.Property(x => x.cat_id).HasColumnName("cat_id");
        builder.Property(x => x.at_id).HasColumnName("at_id");

        builder.Property(x => x.ca_fecha_ingreso)
            .HasColumnName("ca_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.ca_usuario_ingreso)
            .HasColumnName("ca_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ca_estado)
            .HasColumnName("ca_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasCheckConstraint("ck_ca_estado", "ca_estado IN ('A','I')");

        builder.HasOne(x => x.categoria)
            .WithMany(x => x.categoria_atracciones)
            .HasForeignKey(x => x.cat_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_ca_categoria");

        builder.HasOne(x => x.atraccion)
            .WithMany(x => x.categoria_atracciones)
            .HasForeignKey(x => x.at_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_ca_atraccion");
    }
}
