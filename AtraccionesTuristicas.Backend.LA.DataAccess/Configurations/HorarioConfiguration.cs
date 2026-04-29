using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class HorarioConfiguration : IEntityTypeConfiguration<HorarioEntity>
{
    public void Configure(EntityTypeBuilder<HorarioEntity> builder)
    {
        builder.ToTable("horario", "dbo");

        builder.HasKey(x => x.hor_id).HasName("pk_horario");

        builder.Property(x => x.hor_id)
            .HasColumnName("hor_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.hor_guid)
            .HasColumnName("hor_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.at_id)
            .HasColumnName("at_id")
            .IsRequired();

        builder.Property(x => x.hor_fecha)
            .HasColumnName("hor_fecha")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.hor_hora_inicio)
            .HasColumnName("hor_hora_inicio")
            .HasColumnType("time without time zone")
            .IsRequired();

        builder.Property(x => x.hor_hora_fin)
            .HasColumnName("hor_hora_fin")
            .HasColumnType("time without time zone");

        builder.Property(x => x.hor_capacidad_maxima)
            .HasColumnName("hor_capacidad_maxima")
            .IsRequired();

        builder.Property(x => x.hor_cupos_disponibles)
            .HasColumnName("hor_cupos_disponibles")
            .IsRequired();

        builder.Property(x => x.hor_cupos_bloqueados)
            .HasColumnName("hor_cupos_bloqueados")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.hor_fecha_ingreso)
            .HasColumnName("hor_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.hor_usuario_ingreso)
            .HasColumnName("hor_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.hor_ip_ingreso)
            .HasColumnName("hor_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.hor_fecha_mod)
            .HasColumnName("hor_fecha_mod")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.hor_usuario_mod)
            .HasColumnName("hor_usuario_mod")
            .HasMaxLength(100);

        builder.Property(x => x.hor_ip_mod)
            .HasColumnName("hor_ip_mod")
            .HasMaxLength(45);

        builder.Property(x => x.hor_fecha_eliminacion)
            .HasColumnName("hor_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.hor_usuario_eliminacion)
            .HasColumnName("hor_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.hor_ip_eliminacion)
            .HasColumnName("hor_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.hor_estado)
            .HasColumnName("hor_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.Property(x => x.hor_row_version)
            .HasColumnName("hor_row_version")
            .HasColumnType("bigint")
            .IsConcurrencyToken()
            .IsRequired();

        builder.HasIndex(x => x.hor_guid)
            .IsUnique()
            .HasDatabaseName("uk_horario_guid");

        builder.HasIndex(x => new { x.at_id, x.hor_fecha, x.hor_hora_inicio })
            .IsUnique()
            .HasDatabaseName("uk_horario_slot");

        builder.HasCheckConstraint("ck_horario_estado", "hor_estado IN ('A','I','C')");
        builder.HasCheckConstraint("ck_horario_capacidad", "hor_capacidad_maxima > 0");
        builder.HasCheckConstraint("ck_horario_cupos", "hor_cupos_disponibles >= 0 AND hor_cupos_bloqueados >= 0 AND (hor_cupos_disponibles + hor_cupos_bloqueados) <= hor_capacidad_maxima");
        builder.HasCheckConstraint("ck_horario_horas", "(hor_hora_fin IS NULL OR hor_hora_fin > hor_hora_inicio)");
        builder.HasCheckConstraint("ck_horario_eliminacion",
            "((hor_estado = 'I' AND hor_fecha_eliminacion IS NOT NULL) OR (hor_estado = 'A' AND hor_fecha_eliminacion IS NULL))");

        builder.HasOne(x => x.atraccion)
            .WithMany(x => x.horarios)
            .HasForeignKey(x => x.at_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_horario_atraccion");
    }
}
