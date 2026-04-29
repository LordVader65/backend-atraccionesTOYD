using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class IdiomaAtraccionConfiguration : IEntityTypeConfiguration<IdiomaAtraccionEntity>
{
    public void Configure(EntityTypeBuilder<IdiomaAtraccionEntity> builder)
    {
        builder.ToTable("idioma_atraccion", "dbo");

        builder.HasKey(x => new { x.id_id, x.at_id }).HasName("pk_idioma_atraccion");

        builder.Property(x => x.id_id).HasColumnName("id_id");
        builder.Property(x => x.at_id).HasColumnName("at_id");

        builder.Property(x => x.ia_fecha_ingreso)
            .HasColumnName("ia_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.ia_usuario_ingreso)
            .HasColumnName("ia_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ia_estado)
            .HasColumnName("ia_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasCheckConstraint("ck_ia_estado", "ia_estado IN ('A','I')");

        builder.HasOne(x => x.idioma)
            .WithMany(x => x.idioma_atracciones)
            .HasForeignKey(x => x.id_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_ia_idioma");

        builder.HasOne(x => x.atraccion)
            .WithMany(x => x.idioma_atracciones)
            .HasForeignKey(x => x.at_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_ia_atraccion");
    }
}