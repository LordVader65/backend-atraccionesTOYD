using AtraccionesTuristicas.Backend.LA.Business.Configuration;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Services;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Queries;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Services;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProjectDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AtraccionesDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("AtraccionesDb");
            options.UseNpgsql(connectionString);
        });

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        AddRepositories(services);
        AddQueryRepositories(services);
        AddDataManagement(services);
        AddBusiness(services);

        return services;
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IAtraccionIncluyeRepository, AtraccionIncluyeRepository>();
        services.AddScoped<IAtraccionRepository, AtraccionRepository>();
        services.AddScoped<IAuditoriaLogRepository, AuditoriaLogRepository>();
        services.AddScoped<ICategoriaAtraccionRepository, CategoriaAtraccionRepository>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IDatosFacturacionRepository, DatosFacturacionRepository>();
        services.AddScoped<IDestinoRepository, DestinoRepository>();
        services.AddScoped<IFacturaRepository, FacturaRepository>();
        services.AddScoped<IHorarioRepository, HorarioRepository>();
        services.AddScoped<IIdiomaAtraccionRepository, IdiomaAtraccionRepository>();
        services.AddScoped<IIdiomaRepository, IdiomaRepository>();
        services.AddScoped<IImagenAtraccionRepository, ImagenAtraccionRepository>();
        services.AddScoped<IImagenRepository, ImagenRepository>();
        services.AddScoped<IIncluyeRepository, IncluyeRepository>();
        services.AddScoped<IReservaDetalleRepository, ReservaDetalleRepository>();
        services.AddScoped<IReservaRepository, ReservaRepository>();
        services.AddScoped<IPagoRepository, PagoRepository>();
        services.AddScoped<IReservaEstadoHistorialRepository, ReservaEstadoHistorialRepository>();
        services.AddScoped<IReservaProcesosRepository, ReservaProcesosRepository>();
        services.AddScoped<IReseniaRepository, ReseniaRepository>();
        services.AddScoped<IRolRepository, RolRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IUsuarioRolRepository, UsuarioRolRepository>();
    }

    private static void AddQueryRepositories(IServiceCollection services)
    {
        services.AddScoped<AtraccionQueryRepository>();
        services.AddScoped<AuditoriaLogQueryRepository>();
        services.AddScoped<ClienteQueryRepository>();
        services.AddScoped<FacturaQueryRepository>();
        services.AddScoped<HorarioQueryRepository>();
        services.AddScoped<PagoQueryRepository>();
        services.AddScoped<ReservaDetalleQueryRepository>();
        services.AddScoped<ReservaQueryRepository>();
        services.AddScoped<ReseniaQueryRepository>();
        services.AddScoped<TicketQueryRepository>();
    }

    private static void AddDataManagement(IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IAtraccionDataService, AtraccionDataService>();
        services.AddScoped<IAtraccionIncluyeDataService, AtraccionIncluyeDataService>();
        services.AddScoped<IAuditoriaLogDataService, AuditoriaLogDataService>();
        services.AddScoped<ICategoriaAtraccionDataService, CategoriaAtraccionDataService>();
        services.AddScoped<ICategoriaDataService, CategoriaDataService>();
        services.AddScoped<IClienteDataService, ClienteDataService>();
        services.AddScoped<IDatosFacturacionDataService, DatosFacturacionDataService>();
        services.AddScoped<IDestinoDataService, DestinoDataService>();
        services.AddScoped<IFacturaDataService, FacturaDataService>();
        services.AddScoped<IHorarioDataService, HorarioDataService>();
        services.AddScoped<IIdiomaAtraccionDataService, IdiomaAtraccionDataService>();
        services.AddScoped<IIdiomaDataService, IdiomaDataService>();
        services.AddScoped<IImagenAtraccionDataService, ImagenAtraccionDataService>();
        services.AddScoped<IImagenDataService, ImagenDataService>();
        services.AddScoped<IIncluyeDataService, IncluyeDataService>();
        services.AddScoped<IPagoDataService, PagoDataService>();
        services.AddScoped<IReservaDataService, ReservaDataService>();
        services.AddScoped<IReservaDetalleDataService, ReservaDetalleDataService>();
        services.AddScoped<IReservaEstadoHistorialDataService, ReservaEstadoHistorialDataService>();
        services.AddScoped<IReservaProcesosDataService, ReservaProcesosDataService>();
        services.AddScoped<IReseniaDataService, ReseniaDataService>();
        services.AddScoped<IRolDataService, RolDataService>();
        services.AddScoped<ITicketDataService, TicketDataService>();
        services.AddScoped<IUsuarioDataService, UsuarioDataService>();
        services.AddScoped<IUsuarioRolDataService, UsuarioRolDataService>();
    }

    private static void AddBusiness(IServiceCollection services)
    {
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAtraccionService, AtraccionService>();
        services.AddScoped<IAtraccionIncluyeService, AtraccionIncluyeService>();
        services.AddScoped<IAuditoriaLogService, AuditoriaLogService>();
        services.AddScoped<ICategoriaAtraccionService, CategoriaAtraccionService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IDestinoService, DestinoService>();
        services.AddScoped<IFacturaService, FacturaService>();
        services.AddScoped<IHorarioService, HorarioService>();
        services.AddScoped<IIdiomaAtraccionService, IdiomaAtraccionService>();
        services.AddScoped<IIdiomaService, IdiomaService>();
        services.AddScoped<IImagenAtraccionService, ImagenAtraccionService>();
        services.AddScoped<IImagenService, ImagenService>();
        services.AddScoped<IIncluyeService, IncluyeService>();
        services.AddScoped<IPagoService, PagoService>();
        services.AddScoped<IReservaService, ReservaService>();
        services.AddScoped<IReservaDetalleService, ReservaDetalleService>();
        services.AddScoped<IReservaEstadoHistorialService, ReservaEstadoHistorialService>();
        services.AddScoped<IReservaProcesosService, ReservaProcesosService>();
        services.AddScoped<IReseniaService, ReseniaService>();
        services.AddScoped<IRolService, RolService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IUsuarioRolService, UsuarioRolService>();
        services.AddScoped<IUsuarioService, UsuarioService>();
    }
}