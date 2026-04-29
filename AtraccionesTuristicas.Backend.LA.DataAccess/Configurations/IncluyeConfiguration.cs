using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class IncluyeConfiguration : IEntityTypeConfiguration<IncluyeEntity>
{
    public void Configure(EntityTypeBuilder<IncluyeEntity> builder)
    {
        builder.ToTable("incluye", "dbo");

        builder.HasKey(x => x.inc_id).HasName("pk_incluye");

        builder.Property(x => x.inc_id)
            .HasColumnName("inc_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.inc_guid)
            .HasColumnName("inc_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.inc_descripcion)
            .HasColumnName("inc_descripcion")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.inc_tipo)
            .HasColumnName("inc_tipo")
            .HasMaxLength(20)
            .HasDefaultValue("INCLUYE")
            .IsRequired();

        builder.Property(x => x.inc_estado)
            .HasColumnName("inc_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasIndex(x => x.inc_guid)
            .IsUnique()
            .HasDatabaseName("uk_incluye_guid");

        builder.HasIndex(x => new { x.inc_descripcion, x.inc_tipo })
            .IsUnique()
            .HasDatabaseName("uk_incluye_descripcion");

        builder.HasCheckConstraint("ck_incluye_estado", "inc_estado IN ('A','I')");
        builder.HasCheckConstraint("ck_incluye_tipo", "inc_tipo IN ('INCLUYE','NO_INCLUYE')");
    }
}