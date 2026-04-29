using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class ReservaConfiguration : IEntityTypeConfiguration<ReservaEntity>
{
    public void Configure(EntityTypeBuilder<ReservaEntity> builder)
    {
        builder.ToTable("reservas", "dbo");

        builder.HasKey(x => x.rev_id).HasName("pk_reservas");

        builder.Property(x => x.rev_id)
            .HasColumnName("rev_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.rev_guid)
            .HasColumnName("rev_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.rev_codigo)
            .HasColumnName("rev_codigo")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.cli_id)
            .HasColumnName("cli_id")
            .IsRequired();

        builder.Property(x => x.hor_id)
            .HasColumnName("hor_id")
            .IsRequired();

        builder.Property(x => x.rev_fecha_reserva_utc)
            .HasColumnName("rev_fecha_reserva_utc")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.rev_fecha_expiracion_utc)
            .HasColumnName("rev_fecha_expiracion_utc")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.rev_subtotal)
            .HasColumnName("rev_subtotal")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.rev_valor_iva)
            .HasColumnName("rev_valor_iva")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.rev_total)
            .HasColumnName("rev_total")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.rev_porcentaje_iva)
            .HasColumnName("rev_porcentaje_iva")
            .HasColumnType("numeric(5,2)")
            .HasDefaultValue(15.00m)
            .IsRequired();

        builder.Property(x => x.rev_moneda)
            .HasColumnName("rev_moneda")
            .HasMaxLength(3)
            .HasDefaultValue("USD")
            .IsRequired();

        builder.Property(x => x.rev_origen_canal)
            .HasColumnName("rev_origen_canal")
            .HasMaxLength(50)
            .HasDefaultValue("web")
            .IsRequired();

        builder.Property(x => x.rev_codigo_externo)
            .HasColumnName("rev_codigo_externo")
            .HasMaxLength(100);

        builder.Property(x => x.rev_proveedor_externo)
            .HasColumnName("rev_proveedor_externo")
            .HasMaxLength(50);

        builder.Property(x => x.rev_observacion)
            .HasColumnName("rev_observacion")
            .HasMaxLength(500);

        builder.Property(x => x.rev_usuario_ingreso)
            .HasColumnName("rev_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.rev_ip_ingreso)
            .HasColumnName("rev_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.rev_fecha_mod)
            .HasColumnName("rev_fecha_mod")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.rev_usuario_mod)
            .HasColumnName("rev_usuario_mod")
            .HasMaxLength(100);

        builder.Property(x => x.rev_ip_mod)
            .HasColumnName("rev_ip_mod")
            .HasMaxLength(45);

        builder.Property(x => x.rev_fecha_cancelacion_utc)
            .HasColumnName("rev_fecha_cancelacion_utc")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.rev_usuario_cancelacion)
            .HasColumnName("rev_usuario_cancelacion")
            .HasMaxLength(100);

        builder.Property(x => x.rev_ip_cancelacion)
            .HasColumnName("rev_ip_cancelacion")
            .HasMaxLength(45);

        builder.Property(x => x.rev_motivo_cancelacion)
            .HasColumnName("rev_motivo_cancelacion")
            .HasMaxLength(300);

        builder.Property(x => x.rev_cancelada_por)
            .HasColumnName("rev_cancelada_por")
            .HasMaxLength(30);

        builder.Property(x => x.rev_requiere_reembolso)
            .HasColumnName("rev_requiere_reembolso")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.rev_estado)
            .HasColumnName("rev_estado")
            .HasColumnType("varchar(30)")
            .HasDefaultValue("PENDIENTE_PAGO")
            .IsRequired();

        builder.Property(x => x.rev_row_version)
            .HasColumnName("rev_row_version")
            .HasColumnType("bigint")
            .IsConcurrencyToken()
            .IsRequired();

        builder.HasIndex(x => x.rev_guid)
            .IsUnique()
            .HasDatabaseName("uk_reservas_guid");

        builder.HasIndex(x => x.rev_codigo)
            .IsUnique()
            .HasDatabaseName("uk_reservas_codigo");

        builder.HasIndex(x => new { x.rev_proveedor_externo, x.rev_codigo_externo })
            .IsUnique()
            .HasDatabaseName("uk_reservas_externo");

        builder.HasCheckConstraint("ck_reservas_codigo", "dbo.fn_code_text(rev_codigo)");
        builder.HasCheckConstraint("ck_reservas_montos", "rev_subtotal >= 0 AND rev_valor_iva >= 0 AND rev_total >= 0 AND rev_porcentaje_iva >= 0");
        builder.HasCheckConstraint("ck_reservas_total", "rev_total = rev_subtotal + rev_valor_iva");
        builder.HasCheckConstraint("ck_reservas_moneda", "rev_moneda ~ '^[A-Z]{3}$'");
        builder.HasCheckConstraint("ck_reservas_estado", "rev_estado IN ('PENDIENTE_PAGO','CONFIRMADA','PAGADA','FACTURADA','CANCELADA','VENCIDA','USADA','NO_SHOW','REEMBOLSADA')");
        builder.HasCheckConstraint("ck_reservas_cancelacion",
            "((rev_estado IN ('CANCELADA','REEMBOLSADA') AND rev_fecha_cancelacion_utc IS NOT NULL AND dbo.fn_flexible_text(rev_motivo_cancelacion) AND rev_cancelada_por IN ('CLIENTE','ADMIN','SISTEMA')) OR (rev_estado NOT IN ('CANCELADA','REEMBOLSADA') AND rev_fecha_cancelacion_utc IS NULL))");

        builder.HasOne(x => x.cliente)
            .WithMany(x => x.reservas)
            .HasForeignKey(x => x.cli_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_reservas_cliente");

        builder.HasOne(x => x.horario)
            .WithMany(x => x.reservas)
            .HasForeignKey(x => x.hor_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_reservas_horario");
    }
}
