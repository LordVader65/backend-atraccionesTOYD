using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<CategoriaEntity>
{
    public void Configure(EntityTypeBuilder<CategoriaEntity> builder)
    {
        builder.ToTable("categoria", "dbo");

        builder.HasKey(x => x.cat_id).HasName("pk_categoria");

        builder.Property(x => x.cat_id)
            .HasColumnName("cat_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.cat_guid)
            .HasColumnName("cat_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.cat_parent_id)
            .HasColumnName("cat_parent_id");

        builder.Property(x => x.cat_codigo)
            .HasColumnName("cat_codigo")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.cat_nombre)
            .HasColumnName("cat_nombre")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.cat_tipo)
            .HasColumnName("cat_tipo")
            .HasMaxLength(30)
            .HasDefaultValue("TIPO")
            .IsRequired();

        builder.Property(x => x.cat_fecha_ingreso)
            .HasColumnName("cat_fecha_ingreso")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.cat_usuario_ingreso)
            .HasColumnName("cat_usuario_ingreso")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.cat_ip_ingreso)
            .HasColumnName("cat_ip_ingreso")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.cat_fecha_mod)
            .HasColumnName("cat_fecha_mod")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.cat_usuario_mod)
            .HasColumnName("cat_usuario_mod")
            .HasMaxLength(100);

        builder.Property(x => x.cat_ip_mod)
            .HasColumnName("cat_ip_mod")
            .HasMaxLength(45);

        builder.Property(x => x.cat_fecha_eliminacion)
            .HasColumnName("cat_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.cat_usuario_eliminacion)
            .HasColumnName("cat_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.cat_ip_eliminacion)
            .HasColumnName("cat_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.cat_estado)
            .HasColumnName("cat_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasIndex(x => x.cat_guid)
            .IsUnique()
            .HasDatabaseName("uk_categoria_guid");

        builder.HasIndex(x => x.cat_codigo)
            .IsUnique()
            .HasDatabaseName("uk_categoria_codigo");

        builder.HasCheckConstraint("ck_categoria_estado", "cat_estado IN ('A','I')");
        builder.HasCheckConstraint("ck_categoria_tipo", "cat_tipo IN ('TIPO','SUBTIPO','ETIQUETA')");
        builder.HasCheckConstraint("ck_categoria_selfref", "cat_parent_id IS NULL OR cat_parent_id <> cat_id");
        builder.HasCheckConstraint("ck_categoria_eliminacion",
            "((cat_estado = 'I' AND cat_fecha_eliminacion IS NOT NULL) OR (cat_estado = 'A' AND cat_fecha_eliminacion IS NULL))");

        builder.HasOne(x => x.categoria_padre)
            .WithMany(x => x.categorias_hijas)
            .HasForeignKey(x => x.cat_parent_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_categoria_parent");
    }
}
