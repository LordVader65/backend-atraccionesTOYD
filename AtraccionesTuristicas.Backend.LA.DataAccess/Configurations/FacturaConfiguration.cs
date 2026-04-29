using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<FacturaEntity>
{
    public void Configure(EntityTypeBuilder<FacturaEntity> builder)
    {
        builder.ToTable("facturas", "dbo");

        builder.HasKey(x => x.fac_id).HasName("pk_facturas");

        builder.Property(x => x.fac_id)
            .HasColumnName("fac_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.fac_guid)
            .HasColumnName("fac_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.rev_id)
            .HasColumnName("rev_id")
            .IsRequired();

        builder.Property(x => x.pag_id)
            .HasColumnName("pag_id");

        builder.Property(x => x.fac_numero)
            .HasColumnName("fac_numero")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.fac_fecha_emision)
            .HasColumnName("fac_fecha_emision")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.fac_subtotal)
            .HasColumnName("fac_subtotal")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.fac_valor_iva)
            .HasColumnName("fac_valor_iva")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.fac_total)
            .HasColumnName("fac_total")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.fac_moneda)
            .HasColumnName("fac_moneda")
            .HasMaxLength(3)
            .HasDefaultValue("USD")
            .IsRequired();

        builder.Property(x => x.fac_observacion)
            .HasColumnName("fac_observacion")
            .HasMaxLength(500);

        builder.Property(x => x.fac_origen_canal)
            .HasColumnName("fac_origen_canal")
            .HasMaxLength(50);

        builder.Property(x => x.fac_usuario_ingreso)
            .HasColumnName("fac_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.fac_ip_ingreso)
            .HasColumnName("fac_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.fac_fecha_mod)
            .HasColumnName("fac_fecha_mod")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.fac_usuario_mod)
            .HasColumnName("fac_usuario_mod")
            .HasMaxLength(100);

        builder.Property(x => x.fac_ip_mod)
            .HasColumnName("fac_ip_mod")
            .HasMaxLength(45);

        builder.Property(x => x.fac_fecha_eliminacion)
            .HasColumnName("fac_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.fac_usuario_eliminacion)
            .HasColumnName("fac_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.fac_ip_eliminacion)
            .HasColumnName("fac_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.fac_estado)
            .HasColumnName("fac_estado")
            .HasColumnType("varchar(30)")
            .HasDefaultValue("EMITIDA")
            .IsRequired();

        builder.Property(x => x.fac_estado_sri)
            .HasColumnName("fac_estado_sri")
            .HasMaxLength(30);

        builder.Property(x => x.fac_clave_acceso)
            .HasColumnName("fac_clave_acceso")
            .HasMaxLength(100);

        builder.Property(x => x.fac_url_pdf)
            .HasColumnName("fac_url_pdf")
            .HasMaxLength(500);

        builder.Property(x => x.fac_url_xml)
            .HasColumnName("fac_url_xml")
            .HasMaxLength(500);

        builder.Property(x => x.fac_motivo_inhabilitacion)
            .HasColumnName("fac_motivo_inhabilitacion")
            .HasMaxLength(300);

        builder.Property(x => x.fac_row_version)
            .HasColumnName("fac_row_version")
            .HasColumnType("bigint")
            .IsConcurrencyToken()
            .IsRequired();

        builder.HasIndex(x => x.fac_guid)
            .IsUnique()
            .HasDatabaseName("uk_facturas_guid");

        builder.HasIndex(x => x.fac_numero)
            .IsUnique()
            .HasDatabaseName("uk_facturas_numero");

        builder.HasIndex(x => x.rev_id)
            .IsUnique()
            .HasDatabaseName("uk_facturas_reserva");

        builder.HasCheckConstraint("ck_facturas_numero", "dbo.fn_code_text(fac_numero)");
        builder.HasCheckConstraint("ck_facturas_montos", "fac_subtotal >= 0 AND fac_valor_iva >= 0 AND fac_total = fac_subtotal + fac_valor_iva");
        builder.HasCheckConstraint("ck_facturas_moneda", "fac_moneda ~ '^[A-Z]{3}$'");
        builder.HasCheckConstraint("ck_facturas_estado", "fac_estado IN ('EMITIDA','AUTORIZADA','ANULADA','RECHAZADA')");
        builder.HasCheckConstraint("ck_facturas_estado_sri", "fac_estado_sri IS NULL OR fac_estado_sri IN ('PENDIENTE','AUTORIZADA','RECHAZADA','ANULADA')");
        builder.HasCheckConstraint("ck_facturas_clave", "fac_clave_acceso IS NULL OR fac_clave_acceso ~ '^[0-9A-Za-z]{10,100}$'");
        builder.HasCheckConstraint("ck_facturas_urls", "dbo.fn_url_text(fac_url_pdf) AND dbo.fn_url_text(fac_url_xml)");
        builder.HasCheckConstraint("ck_facturas_motivo", "fac_motivo_inhabilitacion IS NULL OR dbo.fn_flexible_text(fac_motivo_inhabilitacion)");
        builder.HasCheckConstraint("ck_facturas_observacion", "fac_observacion IS NULL OR dbo.fn_flexible_text(fac_observacion)");

        builder.HasOne(x => x.reserva)
            .WithMany(x => x.facturas)
            .HasForeignKey(x => x.rev_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_facturas_reserva");

        builder.HasOne(x => x.pago)
            .WithMany(x => x.facturas)
            .HasForeignKey(x => x.pag_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_facturas_pago");
    }
}
