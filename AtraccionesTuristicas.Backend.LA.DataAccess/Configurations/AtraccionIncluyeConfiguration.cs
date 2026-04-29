using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class AtraccionIncluyeConfiguration : IEntityTypeConfiguration<AtraccionIncluyeEntity>
{
    public void Configure(EntityTypeBuilder<AtraccionIncluyeEntity> builder)
    {
        builder.ToTable("atraccion_incluye", "dbo");

        builder.HasKey(x => new { x.inc_id, x.at_id }).HasName("pk_atraccion_incluye");

        builder.Property(x => x.inc_id).HasColumnName("inc_id");
        builder.Property(x => x.at_id).HasColumnName("at_id");

        builder.Property(x => x.ai_fecha_ingreso)
            .HasColumnName("ai_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.ai_usuario_ingreso)
            .HasColumnName("ai_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ai_estado)
            .HasColumnName("ai_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasCheckConstraint("ck_ai_estado", "ai_estado IN ('A','I')");

        builder.HasOne(x => x.incluye)
            .WithMany(x => x.atraccion_incluyes)
            .HasForeignKey(x => x.inc_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_ai_incluye");

        builder.HasOne(x => x.atraccion)
            .WithMany(x => x.atraccion_incluyes)
            .HasForeignKey(x => x.at_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_ai_atraccion");
    }
}
