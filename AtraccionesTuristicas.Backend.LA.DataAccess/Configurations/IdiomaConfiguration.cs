using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class IdiomaConfiguration : IEntityTypeConfiguration<IdiomaEntity>
{
    public void Configure(EntityTypeBuilder<IdiomaEntity> builder)
    {
        builder.ToTable("idioma", "dbo");

        builder.HasKey(x => x.id_id).HasName("pk_idioma");

        builder.Property(x => x.id_id)
            .HasColumnName("id_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.id_guid)
            .HasColumnName("id_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.id_codigo)
            .HasColumnName("id_codigo")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.id_descripcion)
            .HasColumnName("id_descripcion")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(x => x.id_fecha_ingreso)
            .HasColumnName("id_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.id_usuario_ingreso)
            .HasColumnName("id_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.id_ip_ingreso)
            .HasColumnName("id_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.id_estado)
            .HasColumnName("id_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasIndex(x => x.id_guid)
            .IsUnique()
            .HasDatabaseName("uk_idioma_guid");

        builder.HasIndex(x => x.id_codigo)
            .IsUnique()
            .HasDatabaseName("uk_idioma_codigo");

        builder.HasCheckConstraint("ck_idioma_estado", "id_estado IN ('A','I')");
    }
}
