using System.Text.Json.Serialization;
using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Horario;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Ticket;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/atracciones")]
public class AtraccionesController : ControllerBase
{
    private readonly IAtraccionService _atraccionService;
    private readonly ITicketService _ticketService;
    private readonly IHorarioService _horarioService;

    public AtraccionesController(
        IAtraccionService atraccionService,
        ITicketService ticketService,
        IHorarioService horarioService)
    {
        _atraccionService = atraccionService;
        _ticketService = ticketService;
        _horarioService = horarioService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiEnvelope<IReadOnlyCollection<AtraccionListadoApiModel>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetListadoAsync(
        [FromQuery] AtraccionListadoQueryModel query,
        CancellationToken cancellationToken)
    {
        var request = new AtraccionFiltroRequest
        {
            Texto = query.Ciudad,
            Estado = "A",
            Disponible = query.Disponible,
            PageNumber = query.Page,
            PageSize = query.Limit
        };

        var result = await _atraccionService.BuscarAsync(request, cancellationToken);

        var data = result.Items
            .Select(MapToListadoApiModel)
            .ToList();

        var envelope = new ApiEnvelope<IReadOnlyCollection<AtraccionListadoApiModel>>
        {
            Status = StatusCodes.Status200OK,
            Message = data.Count == 0
                ? "No se encontraron atracciones con los filtros aplicados"
                : "Consulta exitosa",
            Data = data,
            Pagination = new PaginationResponse
            {
                Page = result.PageNumber,
                Limit = result.PageSize,
                Total = result.TotalRecords,
                TotalPages = result.TotalPages
            },
            FilterStats = new FilterStatsResponse
            {
                FilteredProductCount = result.TotalRecords,
                UnfilteredProductCount = result.TotalRecords
            },
            Sorters = BuildSorters(),
            DefaultSorter = new SorterResponse
            {
                Name = "Trending",
                Value = "trending"
            },
            _Links = new LinkCollectionApiModel
            {
                Self = BuildSelfLink(query),
                Next = BuildNextLink(query, result.PageNumber, result.TotalPages),
                Prev = BuildPrevLink(query, result.PageNumber)
            }
        };

        return Ok(envelope);
    }

    [HttpGet("{guid:guid}")]
    [ProducesResponseType(typeof(ApiEnvelope<AtraccionDetalleApiModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDetalleAsync(
    [FromRoute] Guid guid,
    CancellationToken cancellationToken)
    {
        var response = await _atraccionService.ObtenerDetallePorGuidAsync(guid, cancellationToken);

        if (response is null)
        {
            return NotFound(ApiErrorResponse.Create(
                status: StatusCodes.Status404NotFound,
                error: "No se encontró la atracción solicitada.",
                path: HttpContext.Request.Path));
        }

        var tickets = await _ticketService.ListarDisponiblesPorAtraccionAsync(response.AtraccionId, cancellationToken);
        var fechaDesde = DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var fechaHasta = fechaDesde.AddMonths(6);
        var horarios = await _horarioService.ListarDisponiblesAsync(
            response.AtraccionId,
            fechaDesde,
            fechaHasta,
            cancellationToken);

        var data = MapToDetalleApiModel(response, tickets, horarios);

        var envelope = new ApiEnvelope<AtraccionDetalleApiModel>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel
            {
                Self = $"/api/v1/atracciones/{guid}",
                Listado = "/api/v1/atracciones"
            }
        };

        return Ok(envelope);
    }

    [HttpGet("filtros")]
    [ProducesResponseType(typeof(ApiEnvelope<FiltrosDisponiblesApiModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetFiltros([FromQuery] string ciudad, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(ciudad))
        {
            return BadRequest(ApiErrorResponse.Create(
                status: StatusCodes.Status400BadRequest,
                error: "El parámetro ciudad es obligatorio.",
                path: HttpContext.Request.Path,
                details: new[] { "Debe enviar el parámetro ciudad en la query string." }));
        }

        var filtros = await _atraccionService.ObtenerFiltrosAsync(ciudad, cancellationToken);

        var data = new FiltrosDisponiblesApiModel
        {
            DestinationFilters = filtros.DestinationFilters.Select(MapFiltro).ToList(),
            TypeFilters = filtros.TypeFilters.Select(MapFiltro).ToList(),
            LabelFilters = filtros.LabelFilters.Select(MapFiltro).ToList(),
            MinRatingFilter = filtros.MinRatingFilter.Select(MapFiltro).ToList(),
            TimeOfDayFilters = filtros.TimeOfDayFilters.Select(MapFiltro).ToList(),
            SupportedLanguageFilters = filtros.SupportedLanguageFilters.Select(MapFiltro).ToList(),
            UfiFilters = filtros.UfiFilters.Select(MapFiltro).ToList()
        };

        var envelope = new ApiEnvelope<FiltrosDisponiblesApiModel>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel
            {
                Self = $"/api/v1/atracciones/filtros?ciudad={Uri.EscapeDataString(ciudad)}",
                Listado = "/api/v1/atracciones"
            }
        };

        return Ok(envelope);
    }

    private static AtraccionListadoApiModel MapToListadoApiModel(AtraccionResponse response)
    {
        return new AtraccionListadoApiModel
        {
            Id = response.AtraccionGuid,
            Nombre = response.Nombre,
            Ciudad = response.DestinoNombre ?? string.Empty,
            Pais = "Ecuador",
            TipoTagname = string.Empty,
            TipoNombre = string.Empty,
            SubtipoTagname = null,
            SubtipoNombre = null,
            Etiquetas = Array.Empty<string>(),
            DescripcionCorta = response.Descripcion ?? string.Empty,
            ImagenPrincipal = string.Empty,
            DuracionMinutos = response.DuracionMinutos ?? 0,
            PrecioDesde = response.PrecioReferencia ?? 0,
            Moneda = "USD",
            Calificacion = 0,
            TotalResenas = response.TotalResenias,
            IdiomasDisponibles = Array.Empty<string>(),
            Disponibilidad = new AtraccionDisponibilidadApiModel
            {
                Disponible = response.Disponible,
                DisponibleHoy = response.Disponible,
                ProximaFechaDisponible = null,
                CuposDisponibles = null
            },
            _Links = new LinkCollectionApiModel
            {
                Self = $"/api/v1/atracciones/{response.AtraccionGuid}",
                Detalle = $"/api/v1/atracciones/{response.AtraccionGuid}",
                Listado = "/api/v1/atracciones"
            }
        };
    }

    private static AtraccionDetalleApiModel MapToDetalleApiModel(
        AtraccionResponse response,
        IReadOnlyCollection<TicketResponse> tickets,
        IReadOnlyCollection<HorarioResponse> horarios)
    {
        var horariosDisponibles = horarios
            .Where(x => string.Equals(x.Estado, "A", StringComparison.OrdinalIgnoreCase) && x.CuposDisponibles > 0)
            .OrderBy(x => x.Fecha)
            .ThenBy(x => x.HoraInicio)
            .Take(10)
            .ToList();

        return new AtraccionDetalleApiModel
        {
            Id = response.AtraccionGuid,
            Nombre = response.Nombre,
            Ciudad = response.DestinoNombre ?? string.Empty,
            Pais = "Ecuador",
            TipoTagname = string.Empty,
            TipoNombre = string.Empty,
            SubtipoTagname = null,
            SubtipoNombre = null,
            Etiquetas = Array.Empty<string>(),
            DescripcionCorta = response.Descripcion ?? string.Empty,
            ImagenPrincipal = string.Empty,
            DuracionMinutos = response.DuracionMinutos ?? 0,
            PrecioDesde = response.PrecioReferencia ?? 0,
            Moneda = "USD",
            Calificacion = 0,
            TotalResenas = response.TotalResenias,
            IdiomasDisponibles = Array.Empty<string>(),
            Disponibilidad = new AtraccionDisponibilidadApiModel
            {
                Disponible = response.Disponible,
                DisponibleHoy = response.Disponible,
                ProximaFechaDisponible = null,
                CuposDisponibles = null
            },
            _Links = new LinkCollectionApiModel
            {
                Self = $"/api/v1/atracciones/{response.AtraccionGuid}",
                Listado = "/api/v1/atracciones"
            },
            Descripcion = response.Descripcion ?? string.Empty,
            Imagenes = Array.Empty<string>(),
            Incluye = Array.Empty<string>(),
            NoIncluye = Array.Empty<string>(),
            PuntoEncuentro = response.PuntoEncuentro,
            IncluyeTransporte = response.IncluyeTransporte,
            IncluyeAcompaniante = response.IncluyeAcompaniante,
            Tickets = tickets
                .Where(x => string.Equals(x.Estado, "A", StringComparison.OrdinalIgnoreCase))
                .Select(MapTicket)
                .ToList(),
            HorariosProximos = horariosDisponibles
                .Select(MapHorario)
                .ToList()
        };
    }

    private static AtraccionTicketApiModel MapTicket(TicketResponse ticket)
    {
        return new AtraccionTicketApiModel
        {
            Id = ticket.TicketGuid.ToString(),
            Guid = ticket.TicketGuid,
            Titulo = ticket.Titulo,
            Descripcion = ticket.Descripcion,
            Precio = ticket.Precio,
            Moneda = ticket.Moneda,
            TipoParticipante = ticket.TipoParticipante,
            MinPorReserva = ticket.MinPorReserva,
            MaxPorReserva = ticket.MaxPorReserva
        };
    }

    private static AtraccionHorarioApiModel MapHorario(HorarioResponse horario)
    {
        return new AtraccionHorarioApiModel
        {
            Id = horario.HorarioGuid.ToString(),
            Guid = horario.HorarioGuid,
            Fecha = horario.Fecha,
            HoraInicio = horario.HoraInicio,
            HoraFin = horario.HoraFin,
            CapacidadMaxima = horario.CapacidadMaxima,
            CuposDisponibles = horario.CuposDisponibles
        };
    }

    private static OpcionFiltroApiModel MapFiltro(AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion.OpcionFiltroResponse filtro)
    {
        return new OpcionFiltroApiModel
        {
            Name = filtro.Name,
            Tagname = filtro.Tagname,
            ProductCount = filtro.ProductCount,
            Image = null,
            ChildFilterOptions = null
        };
    }
    private IReadOnlyCollection<SorterResponse> BuildSorters()
    {
        return new List<SorterResponse>
        {
            new() { Name = "Trending", Value = "trending" },
            new() { Name = "Menor precio", Value = "lowest_price" },
            new() { Name = "Mejor calificación", Value = "highest_weighted_rating" }
        };
    }

    private string BuildSelfLink(AtraccionListadoQueryModel query)
    {
        var parameters = new List<string>();

        if (!string.IsNullOrWhiteSpace(query.Ciudad))
            parameters.Add($"ciudad={Uri.EscapeDataString(query.Ciudad)}");

        if (!string.IsNullOrWhiteSpace(query.Tipo))
            parameters.Add($"tipo={Uri.EscapeDataString(query.Tipo)}");

        if (!string.IsNullOrWhiteSpace(query.Subtipo))
            parameters.Add($"subtipo={Uri.EscapeDataString(query.Subtipo)}");

        if (!string.IsNullOrWhiteSpace(query.Etiqueta))
            parameters.Add($"etiqueta={Uri.EscapeDataString(query.Etiqueta)}");

        if (!string.IsNullOrWhiteSpace(query.Idioma))
            parameters.Add($"idioma={Uri.EscapeDataString(query.Idioma)}");

        if (query.CalificacionMin.HasValue)
            parameters.Add($"calificacion_min={query.CalificacionMin.Value}");

        if (!string.IsNullOrWhiteSpace(query.Horario))
            parameters.Add($"horario={Uri.EscapeDataString(query.Horario)}");

        if (query.Disponible.HasValue)
            parameters.Add($"disponible={query.Disponible.Value.ToString().ToLowerInvariant()}");

        if (!string.IsNullOrWhiteSpace(query.OrdenarPor))
            parameters.Add($"ordenar_por={Uri.EscapeDataString(query.OrdenarPor)}");

        parameters.Add($"page={query.Page}");
        parameters.Add($"limit={query.Limit}");

        return parameters.Count == 0
            ? "/api/v1/atracciones"
            : $"/api/v1/atracciones?{string.Join("&", parameters)}";
    }

    private string? BuildNextLink(AtraccionListadoQueryModel query, int currentPage, long totalPages)
    {
        if (currentPage >= totalPages || totalPages == 0)
        {
            return null;
        }

        var clone = query.Clone();
        clone.Page = currentPage + 1;
        return BuildSelfLink(clone);
    }

    private string? BuildPrevLink(AtraccionListadoQueryModel query, int currentPage)
    {
        if (currentPage <= 1)
        {
            return null;
        }

        var clone = query.Clone();
        clone.Page = currentPage - 1;
        return BuildSelfLink(clone);
    }

    public sealed class AtraccionListadoQueryModel
    {
        [FromQuery(Name = "ciudad")]
        public string? Ciudad { get; set; }

        [FromQuery(Name = "tipo")]
        public string? Tipo { get; set; }

        [FromQuery(Name = "subtipo")]
        public string? Subtipo { get; set; }

        [FromQuery(Name = "etiqueta")]
        public string? Etiqueta { get; set; }

        [FromQuery(Name = "idioma")]
        public string? Idioma { get; set; }

        [FromQuery(Name = "calificacion_min")]
        public decimal? CalificacionMin { get; set; }

        [FromQuery(Name = "horario")]
        public string? Horario { get; set; }

        [FromQuery(Name = "disponible")]
        public bool? Disponible { get; set; }

        [FromQuery(Name = "ordenar_por")]
        public string? OrdenarPor { get; set; } = "trending";

        [FromQuery(Name = "page")]
        public int Page { get; set; } = 1;

        [FromQuery(Name = "limit")]
        public int Limit { get; set; } = 10;

        public AtraccionListadoQueryModel Clone()
        {
            return new AtraccionListadoQueryModel
            {
                Ciudad = Ciudad,
                Tipo = Tipo,
                Subtipo = Subtipo,
                Etiqueta = Etiqueta,
                Idioma = Idioma,
                CalificacionMin = CalificacionMin,
                Horario = Horario,
                Disponible = Disponible,
                OrdenarPor = OrdenarPor,
                Page = Page,
                Limit = Limit
            };
        }
    }
}
