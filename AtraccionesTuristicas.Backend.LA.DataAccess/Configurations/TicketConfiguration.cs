using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<TicketEntity>
{
    public void Configure(EntityTypeBuilder<TicketEntity> builder)
    {
        builder.ToTable("ticket", "dbo");

        builder.HasKey(x => x.tck_id).HasName("pk_ticket");

        builder.Property(x => x.tck_id)
            .HasColumnName("tck_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.tck_guid)
            .HasColumnName("tck_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.at_id)
            .HasColumnName("at_id")
            .IsRequired();

        builder.Property(x => x.tck_titulo)
            .HasColumnName("tck_titulo")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.tck_descripcion)
            .HasColumnName("tck_descripcion")
            .HasMaxLength(300);

        builder.Property(x => x.tck_precio)
            .HasColumnName("tck_precio")
            .HasColumnType("numeric(10,2)")
            .IsRequired();

        builder.Property(x => x.tck_moneda)
            .HasColumnName("tck_moneda")
            .HasMaxLength(3)
            .HasDefaultValue("USD")
            .IsRequired();

        builder.Property(x => x.tck_tipo_participante)
            .HasColumnName("tck_tipo_participante")
            .HasMaxLength(30)
            .HasDefaultValue("ADULTO")
            .IsRequired();

        builder.Property(x => x.tck_min_por_reserva)
            .HasColumnName("tck_min_por_reserva")
            .HasDefaultValue(1)
            .IsRequired();

        builder.Property(x => x.tck_max_por_reserva)
            .HasColumnName("tck_max_por_reserva");

        builder.Property(x => x.tck_fecha_ingreso)
            .HasColumnName("tck_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.tck_usuario_ingreso)
            .HasColumnName("tck_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.tck_ip_ingreso)
            .HasColumnName("tck_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.tck_fecha_mod)
            .HasColumnName("tck_fecha_mod")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.tck_usuario_mod)
            .HasColumnName("tck_usuario_mod")
            .HasMaxLength(100);

        builder.Property(x => x.tck_ip_mod)
            .HasColumnName("tck_ip_mod")
            .HasMaxLength(45);

        builder.Property(x => x.tck_fecha_eliminacion)
            .HasColumnName("tck_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.tck_usuario_eliminacion)
            .HasColumnName("tck_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.tck_ip_eliminacion)
            .HasColumnName("tck_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.tck_estado)
            .HasColumnName("tck_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.Property(x => x.tck_row_version)
            .HasColumnName("tck_row_version")
            .HasColumnType("bigint")
            .IsConcurrencyToken()
            .IsRequired();

        builder.HasIndex(x => x.tck_guid)
            .IsUnique()
            .HasDatabaseName("uk_ticket_guid");

        builder.HasIndex(x => new { x.at_id, x.tck_titulo })
            .IsUnique()
            .HasDatabaseName("uk_ticket_at_titulo");

        builder.HasCheckConstraint("ck_ticket_estado", "tck_estado IN ('A','I')");
        builder.HasCheckConstraint("ck_ticket_precio", "tck_precio >= 0");
        builder.HasCheckConstraint("ck_ticket_moneda", "tck_moneda ~ '^[A-Z]{3}$'");
        builder.HasCheckConstraint("ck_ticket_tipo_participante",
            "tck_tipo_participante IN ('ADULTO','NINO','SENIOR','ESTUDIANTE','GRUPO','GENERAL')");
        builder.HasCheckConstraint("ck_ticket_limites", "tck_min_por_reserva > 0 AND (tck_max_por_reserva IS NULL OR tck_max_por_reserva >= tck_min_por_reserva)");
        builder.HasCheckConstraint("ck_ticket_eliminacion",
            "((tck_estado = 'I' AND tck_fecha_eliminacion IS NOT NULL) OR (tck_estado = 'A' AND tck_fecha_eliminacion IS NULL))");

        builder.HasOne(x => x.atraccion)
            .WithMany(x => x.tickets)
            .HasForeignKey(x => x.at_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_ticket_atraccion");
    }
}