using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class DatosFacturacionConfiguration : IEntityTypeConfiguration<DatosFacturacionEntity>
{
    public void Configure(EntityTypeBuilder<DatosFacturacionEntity> builder)
    {
        builder.ToTable("datos_facturacion", "dbo");

        builder.HasKey(x => x.dfac_id).HasName("pk_datos_facturacion");

        builder.Property(x => x.dfac_id)
            .HasColumnName("dfac_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.dfac_guid)
            .HasColumnName("dfac_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.fac_id)
            .HasColumnName("fac_id")
            .IsRequired();

        builder.Property(x => x.dfac_tipo_identificacion)
            .HasColumnName("dfac_tipo_identificacion")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.dfac_numero_identificacion)
            .HasColumnName("dfac_numero_identificacion")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.dfac_razon_social)
            .HasColumnName("dfac_razon_social")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.dfac_nombre)
            .HasColumnName("dfac_nombre")
            .HasMaxLength(100);

        builder.Property(x => x.dfac_apellido)
            .HasColumnName("dfac_apellido")
            .HasMaxLength(100);

        builder.Property(x => x.dfac_correo)
            .HasColumnName("dfac_correo")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.dfac_telefono)
            .HasColumnName("dfac_telefono")
            .HasMaxLength(20);

        builder.Property(x => x.dfac_direccion)
            .HasColumnName("dfac_direccion")
            .HasMaxLength(300)
            .IsRequired();

        builder.HasIndex(x => x.dfac_guid)
            .IsUnique()
            .HasDatabaseName("uk_datos_facturacion_guid");

        builder.HasIndex(x => x.fac_id)
            .IsUnique()
            .HasDatabaseName("uk_datos_facturacion_fac");

        builder.HasCheckConstraint("ck_dfac_tipo_identificacion", "dfac_tipo_identificacion IN ('CEDULA','RUC','PASAPORTE','OTRO')");
        builder.HasCheckConstraint("ck_dfac_numero", "dbo.fn_identificacion_text(dfac_tipo_identificacion, dfac_numero_identificacion)");
        builder.HasCheckConstraint("ck_dfac_razon", "dbo.fn_flexible_text(dfac_razon_social)");
        builder.HasCheckConstraint("ck_dfac_nombre", "(dfac_nombre IS NULL OR dbo.fn_name_text(dfac_nombre)) AND (dfac_apellido IS NULL OR dbo.fn_name_text(dfac_apellido))");
        builder.HasCheckConstraint("ck_dfac_correo", "dbo.fn_email_text(dfac_correo)");
        builder.HasCheckConstraint("ck_dfac_telefono", "dbo.fn_phone_text(dfac_telefono)");
        builder.HasCheckConstraint("ck_dfac_direccion", "dbo.fn_flexible_text(dfac_direccion)");

        builder.HasOne(x => x.factura)
            .WithMany(x => x.datos_facturacion)
            .HasForeignKey(x => x.fac_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_datos_facturacion_fac");
    }
}
