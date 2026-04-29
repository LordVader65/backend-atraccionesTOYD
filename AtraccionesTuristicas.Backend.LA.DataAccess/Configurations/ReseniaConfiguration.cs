using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class ReseniaConfiguration : IEntityTypeConfiguration<ReseniaEntity>
{
    public void Configure(EntityTypeBuilder<ReseniaEntity> builder)
    {
        builder.ToTable("resenia", "dbo");

        builder.HasKey(x => x.rsn_id).HasName("pk_resenia");

        builder.Property(x => x.rsn_id)
            .HasColumnName("rsn_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.rsn_guid)
            .HasColumnName("rsn_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.at_id)
            .HasColumnName("at_id")
            .IsRequired();

        builder.Property(x => x.rev_id)
            .HasColumnName("rev_id")
            .IsRequired();

        builder.Property(x => x.rsn_comentario)
            .HasColumnName("rsn_comentario")
            .HasMaxLength(1000);

        builder.Property(x => x.rsn_rating)
            .HasColumnName("rsn_rating")
            .HasColumnType("smallint")
            .IsRequired();

        builder.Property(x => x.rsn_fecha_creacion)
            .HasColumnName("rsn_fecha_creacion")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.rsn_usuario_creacion)
            .HasColumnName("rsn_usuario_creacion")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.rsn_ip_creacion)
            .HasColumnName("rsn_ip_creacion")
            .HasMaxLength(45)
            .IsRequired();

        builder.Property(x => x.rsn_fecha_mod)
            .HasColumnName("rsn_fecha_mod")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.rsn_usuario_mod)
            .HasColumnName("rsn_usuario_mod")
            .HasMaxLength(100);

        builder.Property(x => x.rsn_ip_mod)
            .HasColumnName("rsn_ip_mod")
            .HasMaxLength(45);

        builder.Property(x => x.rsn_fecha_eliminacion)
            .HasColumnName("rsn_fecha_eliminacion")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.rsn_usuario_eliminacion)
            .HasColumnName("rsn_usuario_eliminacion")
            .HasMaxLength(100);

        builder.Property(x => x.rsn_ip_eliminacion)
            .HasColumnName("rsn_ip_eliminacion")
            .HasMaxLength(45);

        builder.Property(x => x.rsn_estado)
            .HasColumnName("rsn_estado")
            .HasColumnType("char(1)")
            .HasDefaultValue("A")
            .IsRequired();

        builder.HasIndex(x => x.rsn_guid)
            .IsUnique()
            .HasDatabaseName("uk_resenia_guid");

        builder.HasIndex(x => x.rev_id)
            .IsUnique()
            .HasDatabaseName("uk_resenia_reserva");

        builder.HasCheckConstraint("ck_resenia_estado", "rsn_estado IN ('A','I','M')");
        builder.HasCheckConstraint("ck_resenia_rating", "rsn_rating BETWEEN 1 AND 5");
        builder.HasCheckConstraint("ck_resenia_eliminacion",
            "((rsn_estado = 'I' AND rsn_fecha_eliminacion IS NOT NULL) OR (rsn_estado = 'A' AND rsn_fecha_eliminacion IS NULL))");

        builder.HasOne(x => x.atraccion)
            .WithMany(x => x.resenias)
            .HasForeignKey(x => x.at_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_resenia_atraccion");

        builder.HasOne(x => x.reserva)
            .WithMany(x => x.resenias)
            .HasForeignKey(x => x.rev_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_resenia_reserva");
    }
}