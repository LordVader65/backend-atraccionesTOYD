using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<ClienteEntity>
{
    public void Configure(EntityTypeBuilder<ClienteEntity> builder)
    {
        builder.ToTable("clientes", "dbo");

        builder.HasKey(x => x.cli_id).HasName("pk_clientes");

        builder.Property(x => x.cli_id)
            .HasColumnName("cli_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.cli_guid)
            .HasColumnName("cli_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.usu_id)
            .HasColumnName("usu_id")
            .IsRequired();

        builder.Property(x => x.cli_tipo_identificacion)
            .HasColumnName("cli_tipo_identificacion")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.cli_numero_identificacion)
            .HasColumnName("cli_numero_identificacion")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.cli_nombres)
            .HasColumnName("cli_nombres")
            .HasMaxLength(100);

        builder.Property(x => x.cli_apellidos)
            .HasColumnName("cli_apellidos")
            .HasMaxLength(100);

        builder.Property(x => x.cli_razon_social)
            .HasColumnName("cli_razon_social")
            .HasMaxLength(200);

        builder.Property(x => x.cli_correo)
            .HasColumnName("cli_correo")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.cli_telefono)
            .HasColumnName("cli_telefono")
            .HasMaxLength(20);

        builder.Property(x => x.cli_direccion)
            .HasColumnName("cli_direccion")
            .HasMaxLength(300);

        builder.Property(x => x.cli_fecha_ingreso)
            .HasColumnName("cli_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.cli_usuario_ingreso)
            .HasColumnName("cli_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.cli_ip_ingreso)
            .HasColumnName("cli_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.cli_fecha_eliminacion)
            .HasColumnName("cli_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.cli_usuario_eliminacion)
            .HasColumnName("cli_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.cli_ip_eliminacion)
            .HasColumnName("cli_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.cli_estado)
            .HasColumnName("cli_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.Property(x => x.cli_row_version)
            .HasColumnName("cli_row_version")
            .HasColumnType("bigint")
            .IsConcurrencyToken()
            .IsRequired();

        builder.HasIndex(x => x.cli_guid)
            .IsUnique()
            .HasDatabaseName("uk_clientes_guid");

        builder.HasIndex(x => x.cli_numero_identificacion)
            .IsUnique()
            .HasDatabaseName("uk_clientes_num_identificacion");

        builder.HasCheckConstraint("ck_clientes_estado", "cli_estado IN ('A','I','S')");
        builder.HasCheckConstraint("ck_clientes_tipo_id",
            "cli_tipo_identificacion IN ('CEDULA','RUC','PASAPORTE','OTRO')");
        builder.HasCheckConstraint("ck_clientes_persona",
            "((cli_razon_social IS NOT NULL) OR (cli_nombres IS NOT NULL AND cli_apellidos IS NOT NULL))");
        builder.HasCheckConstraint("ck_clientes_eliminacion",
            "((cli_estado = 'I' AND cli_fecha_eliminacion IS NOT NULL) OR (cli_estado = 'A' AND cli_fecha_eliminacion IS NULL))");

        builder.HasOne(x => x.usuario)
            .WithMany(x => x.clientes)
            .HasForeignKey(x => x.usu_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_clientes_usuario");
    }
}
