using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class PagoConfiguration : IEntityTypeConfiguration<PagoEntity>
{
    public void Configure(EntityTypeBuilder<PagoEntity> builder)
    {
        builder.ToTable("pagos", "dbo");

        builder.HasKey(x => x.pag_id).HasName("pk_pagos");

        builder.Property(x => x.pag_id)
            .HasColumnName("pag_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.pag_guid)
            .HasColumnName("pag_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.rev_id)
            .HasColumnName("rev_id")
            .IsRequired();

        builder.Property(x => x.pag_metodo)
            .HasColumnName("pag_metodo")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.pag_estado)
            .HasColumnName("pag_estado")
            .HasMaxLength(30)
            .HasDefaultValue("PENDIENTE")
            .IsRequired();

        builder.Property(x => x.pag_monto)
            .HasColumnName("pag_monto")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.pag_moneda)
            .HasColumnName("pag_moneda")
            .HasMaxLength(3)
            .HasDefaultValue("USD")
            .IsRequired();

        builder.Property(x => x.pag_referencia_externa)
            .HasColumnName("pag_referencia_externa")
            .HasMaxLength(100);

        builder.Property(x => x.pag_autorizacion)
            .HasColumnName("pag_autorizacion")
            .HasMaxLength(100);

        builder.Property(x => x.pag_mensaje_respuesta)
            .HasColumnName("pag_mensaje_respuesta")
            .HasMaxLength(500);

        builder.Property(x => x.pag_fecha_intento)
            .HasColumnName("pag_fecha_intento")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.pag_fecha_confirmacion)
            .HasColumnName("pag_fecha_confirmacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.pag_origen_canal)
            .HasColumnName("pag_origen_canal")
            .HasMaxLength(50)
            .HasDefaultValue("web")
            .IsRequired();

        builder.Property(x => x.pag_usuario_ingreso)
            .HasColumnName("pag_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.pag_ip_ingreso)
            .HasColumnName("pag_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.HasIndex(x => x.pag_guid)
            .IsUnique()
            .HasDatabaseName("uk_pagos_guid");

        builder.HasIndex(x => x.pag_referencia_externa)
            .IsUnique()
            .HasDatabaseName("uk_pagos_referencia");

        builder.HasCheckConstraint("ck_pagos_metodo", "pag_metodo IN ('TARJETA','TRANSFERENCIA','EFECTIVO','PAYPAL','PASARELA','OTRO')");
        builder.HasCheckConstraint("ck_pagos_estado", "pag_estado IN ('PENDIENTE','APROBADO','RECHAZADO','ANULADO','REEMBOLSADO')");
        builder.HasCheckConstraint("ck_pagos_monto", "pag_monto > 0");
        builder.HasCheckConstraint("ck_pagos_moneda", "pag_moneda ~ '^[A-Z]{3}$'");
        builder.HasCheckConstraint("ck_pagos_referencia", "pag_referencia_externa IS NULL OR dbo.fn_code_text(pag_referencia_externa)");
        builder.HasCheckConstraint("ck_pagos_autorizacion", "pag_autorizacion IS NULL OR dbo.fn_code_text(pag_autorizacion)");
        builder.HasCheckConstraint("ck_pagos_mensaje", "pag_mensaje_respuesta IS NULL OR dbo.fn_flexible_text(pag_mensaje_respuesta)");
        builder.HasCheckConstraint("ck_pagos_confirmacion", "(pag_estado='APROBADO' AND pag_fecha_confirmacion IS NOT NULL) OR pag_estado <> 'APROBADO'");
        builder.HasCheckConstraint("ck_pagos_ip", "dbo.fn_ip_text(pag_ip_ingreso)");

        builder.HasOne(x => x.reserva)
            .WithMany(x => x.pagos)
            .HasForeignKey(x => x.rev_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_pagos_reserva");
    }
}

