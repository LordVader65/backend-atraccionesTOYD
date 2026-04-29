using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class AtraccionConfiguration : IEntityTypeConfiguration<AtraccionEntity>
{
    public void Configure(EntityTypeBuilder<AtraccionEntity> builder)
    {
        builder.ToTable("atraccion", "dbo");

        builder.HasKey(x => x.at_id).HasName("pk_atraccion");

        builder.Property(x => x.at_id)
            .HasColumnName("at_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.at_guid)
            .HasColumnName("at_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.des_id)
            .HasColumnName("des_id")
            .IsRequired();

        builder.Property(x => x.at_num_establecimiento)
            .HasColumnName("at_num_establecimiento")
            .HasMaxLength(30);

        builder.Property(x => x.at_nombre)
            .HasColumnName("at_nombre")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.at_descripcion_corta)
            .HasColumnName("at_descripcion_corta")
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(x => x.at_descripcion)
            .HasColumnName("at_descripcion")
            .HasMaxLength(2500);

        builder.Property(x => x.at_total_resenias)
            .HasColumnName("at_total_resenias")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.at_rating_promedio)
            .HasColumnName("at_rating_promedio")
            .HasColumnType("numeric(3,2)")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.at_direccion)
            .HasColumnName("at_direccion")
            .HasMaxLength(300);

        builder.Property(x => x.at_duracion_minutos)
            .HasColumnName("at_duracion_minutos");

        builder.Property(x => x.at_punto_encuentro)
            .HasColumnName("at_punto_encuentro")
            .HasMaxLength(300);

        builder.Property(x => x.at_precio_referencia)
            .HasColumnName("at_precio_referencia")
            .HasColumnType("numeric(10,2)");

        builder.Property(x => x.at_moneda)
            .HasColumnName("at_moneda")
            .HasMaxLength(3)
            .HasDefaultValue("USD")
            .IsRequired();

        builder.Property(x => x.at_incluye_acompaniante)
            .HasColumnName("at_incluye_acompaniante")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.at_incluye_transporte)
            .HasColumnName("at_incluye_transporte")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.at_disponible)
            .HasColumnName("at_disponible")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(x => x.at_fecha_ingreso)
            .HasColumnName("at_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.at_usuario_ingreso)
            .HasColumnName("at_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.at_ip_ingreso)
            .HasColumnName("at_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.at_fecha_mod)
            .HasColumnName("at_fecha_mod")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.at_usuario_mod)
            .HasColumnName("at_usuario_mod")
            .HasMaxLength(100);

        builder.Property(x => x.at_ip_mod)
            .HasColumnName("at_ip_mod")
            .HasMaxLength(45);

        builder.Property(x => x.at_fecha_eliminacion)
            .HasColumnName("at_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.at_usuario_eliminacion)
            .HasColumnName("at_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.at_ip_eliminacion)
            .HasColumnName("at_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.at_estado)
            .HasColumnName("at_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.Property(x => x.at_row_version)
            .HasColumnName("at_row_version")
            .HasColumnType("bigint")
            .IsConcurrencyToken()
            .IsRequired();

        builder.HasIndex(x => x.at_guid)
            .IsUnique()
            .HasDatabaseName("uk_atraccion_guid");

        builder.HasCheckConstraint("ck_atraccion_estado", "at_estado IN ('A','I')");
        builder.HasCheckConstraint("ck_atraccion_precio", "(at_precio_referencia IS NULL OR at_precio_referencia >= 0)");
        builder.HasCheckConstraint("ck_atraccion_duracion", "(at_duracion_minutos IS NULL OR at_duracion_minutos > 0)");
        builder.HasCheckConstraint("ck_atraccion_resenias", "at_total_resenias >= 0 AND at_rating_promedio BETWEEN 0 AND 5");
        builder.HasCheckConstraint("ck_atraccion_moneda", "at_moneda ~ '^[A-Z]{3}$'");
        builder.HasCheckConstraint("ck_atraccion_eliminacion",
            "((at_estado = 'I' AND at_fecha_eliminacion IS NOT NULL) OR (at_estado = 'A' AND at_fecha_eliminacion IS NULL))");

        builder.HasOne(x => x.destino)
            .WithMany(x => x.atracciones)
            .HasForeignKey(x => x.des_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_atraccion_destino");
    }
}