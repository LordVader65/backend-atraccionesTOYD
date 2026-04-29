using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class ReservaDetalleConfiguration : IEntityTypeConfiguration<ReservaDetalleEntity>
{
    public void Configure(EntityTypeBuilder<ReservaDetalleEntity> builder)
    {
        builder.ToTable("reserva_detalle", "dbo");

        builder.HasKey(x => x.rdet_id).HasName("pk_reserva_detalle");

        builder.Property(x => x.rdet_id)
            .HasColumnName("rdet_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.rdet_guid)
            .HasColumnName("rdet_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.rev_id)
            .HasColumnName("rev_id")
            .IsRequired();

        builder.Property(x => x.tck_id)
            .HasColumnName("tck_id")
            .IsRequired();

        builder.Property(x => x.rdet_cantidad)
            .HasColumnName("rdet_cantidad")
            .IsRequired();

        builder.Property(x => x.rdet_precio_unit)
            .HasColumnName("rdet_precio_unit")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.rdet_subtotal)
            .HasColumnName("rdet_subtotal")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.rdet_fecha_ingreso)
            .HasColumnName("rdet_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.rdet_usuario_ingreso)
            .HasColumnName("rdet_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.rdet_ip_ingreso)
            .HasColumnName("rdet_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.rdet_estado)
            .HasColumnName("rdet_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasIndex(x => x.rdet_guid)
            .IsUnique()
            .HasDatabaseName("uk_rdet_guid");

        builder.HasIndex(x => new { x.rev_id, x.tck_id })
            .IsUnique()
            .HasDatabaseName("uk_rdet_rev_tck");

        builder.HasCheckConstraint("ck_rdet_estado", "rdet_estado IN ('A','I')");
        builder.HasCheckConstraint("ck_rdet_cantidad", "rdet_cantidad > 0");
        builder.HasCheckConstraint("ck_rdet_precio_unit", "rdet_precio_unit >= 0");
        builder.HasCheckConstraint("ck_rdet_subtotal", "rdet_subtotal >= 0");
        builder.HasCheckConstraint("ck_rdet_subtotal_calc", "rdet_subtotal = rdet_cantidad * rdet_precio_unit");

        builder.HasOne(x => x.reserva)
            .WithMany(x => x.reserva_detalles)
            .HasForeignKey(x => x.rev_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_rdet_reserva");

        builder.HasOne(x => x.ticket)
            .WithMany(x => x.reserva_detalles)
            .HasForeignKey(x => x.tck_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_rdet_ticket");
    }
}
