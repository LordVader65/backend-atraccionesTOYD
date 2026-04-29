using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class AuditoriaLogConfiguration : IEntityTypeConfiguration<AuditoriaLogEntity>
{
    public void Configure(EntityTypeBuilder<AuditoriaLogEntity> builder)
    {
        builder.ToTable("auditoria_log", "dbo");

        builder.HasKey(x => x.log_id).HasName("pk_auditoria_log");

        builder.Property(x => x.log_id)
            .HasColumnName("log_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.log_guid)
            .HasColumnName("log_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.log_tabla)
            .HasColumnName("log_tabla")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.log_operacion)
            .HasColumnName("log_operacion")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.log_registro_id)
            .HasColumnName("log_registro_id");

        builder.Property(x => x.log_registro_guid)
            .HasColumnName("log_registro_guid")
            .HasColumnType("uuid");

        builder.Property(x => x.log_datos_anteriores)
            .HasColumnName("log_datos_anteriores")
            .HasColumnType("text");

        builder.Property(x => x.log_datos_nuevos)
            .HasColumnName("log_datos_nuevos")
            .HasColumnType("text");

        builder.Property(x => x.log_fecha_utc)
            .HasColumnName("log_fecha_utc")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.log_usuario)
            .HasColumnName("log_usuario")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.log_ip)
            .HasColumnName("log_ip")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.log_origen_canal)
            .HasColumnName("log_origen_canal")
            .HasMaxLength(100);

        builder.HasIndex(x => x.log_guid)
            .IsUnique()
            .HasDatabaseName("uk_auditoria_log_guid");

        builder.HasCheckConstraint("ck_auditoria_log_operacion",
            "log_operacion IN ('INSERT','UPDATE','DELETE')");
        builder.HasCheckConstraint("ck_auditoria_log_json_insert",
            "(log_operacion <> 'INSERT' OR log_datos_anteriores IS NULL)");
        builder.HasCheckConstraint("ck_auditoria_log_json_delete",
            "(log_operacion <> 'DELETE' OR log_datos_nuevos IS NULL)");
    }
}
