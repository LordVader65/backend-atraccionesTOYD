using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Configurations;

public class ReservaEstadoHistorialConfiguration : IEntityTypeConfiguration<ReservaEstadoHistorialEntity>
{
    public void Configure(EntityTypeBuilder<ReservaEstadoHistorialEntity> builder)
    {
        builder.ToTable("reserva_estado_historial", "dbo");

        builder.HasKey(x => x.reh_id).HasName("pk_reserva_estado_historial");

        builder.Property(x => x.reh_id)
            .HasColumnName("reh_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.reh_guid)
            .HasColumnName("reh_guid")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(x => x.rev_id)
            .HasColumnName("rev_id")
            .IsRequired();

        builder.Property(x => x.reh_estado_anterior)
            .HasColumnName("reh_estado_anterior")
            .HasMaxLength(30);

        builder.Property(x => x.reh_estado_nuevo)
            .HasColumnName("reh_estado_nuevo")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.reh_motivo)
            .HasColumnName("reh_motivo")
            .HasMaxLength(300);

        builder.Property(x => x.reh_fecha_utc)
            .HasColumnName("reh_fecha_utc")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.Property(x => x.reh_usuario)
            .HasColumnName("reh_usuario")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.reh_ip)
            .HasColumnName("reh_ip")
            .HasMaxLength(45)
            .IsRequired();

        builder.HasCheckConstraint("ck_reh_estado", "reh_estado_nuevo IN ('PENDIENTE_PAGO','CONFIRMADA','PAGADA','FACTURADA','CANCELADA','VENCIDA','USADA','NO_SHOW','REEMBOLSADA')");
        builder.HasCheckConstraint("ck_reh_motivo", "reh_motivo IS NULL OR dbo.fn_flexible_text(reh_motivo)");
        builder.HasCheckConstraint("ck_reh_ip", "dbo.fn_ip_text(reh_ip)");

        builder.HasOne(x => x.reserva)
            .WithMany(x => x.reserva_estado_historial)
            .HasForeignKey(x => x.rev_id)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_reh_reserva");
    }
}

