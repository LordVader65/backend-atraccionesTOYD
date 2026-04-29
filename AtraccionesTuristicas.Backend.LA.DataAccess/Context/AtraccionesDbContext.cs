using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Context;

public class AtraccionesDbContext : DbContext
{
    public AtraccionesDbContext(DbContextOptions<AtraccionesDbContext> options)
        : base(options)
    {
    }

    public DbSet<RolEntity> roles => Set<RolEntity>();
    public DbSet<UsuarioEntity> usuario => Set<UsuarioEntity>();
    public DbSet<UsuarioRolEntity> usuarioxroles => Set<UsuarioRolEntity>();
    public DbSet<ClienteEntity> clientes => Set<ClienteEntity>();

    public DbSet<DestinoEntity> destino => Set<DestinoEntity>();
    public DbSet<CategoriaEntity> categoria => Set<CategoriaEntity>();
    public DbSet<IdiomaEntity> idioma => Set<IdiomaEntity>();
    public DbSet<IncluyeEntity> incluye => Set<IncluyeEntity>();
    public DbSet<ImagenEntity> imagen => Set<ImagenEntity>();

    public DbSet<AtraccionEntity> atraccion => Set<AtraccionEntity>();
    public DbSet<CategoriaAtraccionEntity> categoria_atraccion => Set<CategoriaAtraccionEntity>();
    public DbSet<IdiomaAtraccionEntity> idioma_atraccion => Set<IdiomaAtraccionEntity>();
    public DbSet<ImagenAtraccionEntity> imagen_atraccion => Set<ImagenAtraccionEntity>();
    public DbSet<AtraccionIncluyeEntity> atraccion_incluye => Set<AtraccionIncluyeEntity>();

    public DbSet<TicketEntity> ticket => Set<TicketEntity>();
    public DbSet<HorarioEntity> horario => Set<HorarioEntity>();

    public DbSet<ReservaEntity> reservas => Set<ReservaEntity>();
    public DbSet<ReservaDetalleEntity> reserva_detalle => Set<ReservaDetalleEntity>();
    public DbSet<PagoEntity> pagos => Set<PagoEntity>();
    public DbSet<FacturaEntity> facturas => Set<FacturaEntity>();
    public DbSet<DatosFacturacionEntity> datos_facturacion => Set<DatosFacturacionEntity>();
    public DbSet<ReservaEstadoHistorialEntity> reserva_estado_historial => Set<ReservaEstadoHistorialEntity>();
    public DbSet<ReseniaEntity> resenia => Set<ReseniaEntity>();

    public DbSet<AuditoriaLogEntity> auditoria_log => Set<AuditoriaLogEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("dbo");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AtraccionesDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}