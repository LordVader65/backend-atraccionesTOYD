using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class AtraccionBusinessMapper
{
    public static AtraccionFiltroDataModel ToDataModel(AtraccionFiltroRequest request)
    {
        return new AtraccionFiltroDataModel
        {
            Texto = request.Texto,
            DestinoId = request.DestinoId,
            Disponible = request.Disponible,
            Estado = request.Estado,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public static AtraccionDataModel ToDataModel(CrearAtraccionRequest request)
    {
        return new AtraccionDataModel
        {
            DestinoId = request.DestinoId,
            NumeroEstablecimiento = request.NumeroEstablecimiento,
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Direccion = request.Direccion,
            DuracionMinutos = request.DuracionMinutos,
            PuntoEncuentro = request.PuntoEncuentro,
            PrecioReferencia = request.PrecioReferencia,
            IncluyeAcompaniante = request.IncluyeAcompaniante,
            IncluyeTransporte = request.IncluyeTransporte,
            Disponible = request.Disponible,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso,
            IpIngreso = request.IpIngreso,
            Estado = "A",
            TotalResenias = 0
        };
    }

    public static AtraccionDataModel ToDataModel(ActualizarAtraccionRequest request, AtraccionDataModel current)
    {
        return new AtraccionDataModel
        {
            AtraccionId = current.AtraccionId,
            AtraccionGuid = current.AtraccionGuid,
            DestinoId = request.DestinoId,
            NumeroEstablecimiento = request.NumeroEstablecimiento,
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            TotalResenias = request.TotalResenias,
            Direccion = request.Direccion,
            DuracionMinutos = request.DuracionMinutos,
            PuntoEncuentro = request.PuntoEncuentro,
            PrecioReferencia = request.PrecioReferencia,
            IncluyeAcompaniante = request.IncluyeAcompaniante,
            IncluyeTransporte = request.IncluyeTransporte,
            Disponible = request.Disponible,
            FechaIngreso = current.FechaIngreso,
            UsuarioIngreso = current.UsuarioIngreso,
            IpIngreso = current.IpIngreso,
            FechaModificacion = DateTime.UtcNow,
            Estado = request.Estado,
            Destino = current.Destino
        };
    }

    public static AtraccionResponse ToResponse(AtraccionDataModel model)
    {
        return new AtraccionResponse
        {
            AtraccionId = model.AtraccionId,
            AtraccionGuid = model.AtraccionGuid,
            DestinoId = model.DestinoId,
            NumeroEstablecimiento = model.NumeroEstablecimiento,
            Nombre = model.Nombre,
            Descripcion = model.Descripcion,
            TotalResenias = model.TotalResenias,
            Direccion = model.Direccion,
            DuracionMinutos = model.DuracionMinutos,
            PuntoEncuentro = model.PuntoEncuentro,
            PrecioReferencia = model.PrecioReferencia,
            IncluyeAcompaniante = model.IncluyeAcompaniante,
            IncluyeTransporte = model.IncluyeTransporte,
            Disponible = model.Disponible,
            FechaIngreso = model.FechaIngreso,
            Estado = model.Estado,
            DestinoNombre = model.Destino?.Nombre
        };
    }

    public static PagedResponse<AtraccionResponse> ToPagedResponse(DataPageResult<AtraccionDataModel> result)
    {
        return new PagedResponse<AtraccionResponse>
        {
            Items = result.Items.Select(ToResponse).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        };
    }

    public static AtraccionResponse? ToNullableResponse(AtraccionDataModel? model)
    {
        return model is null ? null : ToResponse(model);
    }

    public static FiltrosDisponiblesResponse ToFiltrosResponse(IReadOnlyCollection<AtraccionDataModel> atracciones, string ciudad)
    {
        var destinationFilters = atracciones
            .Where(x => x.Destino is not null)
            .GroupBy(x => x.Destino!.Nombre)
            .Select(g => new OpcionFiltroResponse
            {
                Name = g.Key,
                Tagname = Slugify(g.Key),
                ProductCount = g.Count()
            })
            .OrderBy(x => x.Name)
            .ToList();

        var typeFilters = atracciones
            .SelectMany(x => InferirTipos(x))
            .GroupBy(x => x)
            .Select(g => new OpcionFiltroResponse
            {
                Name = g.Key,
                Tagname = Slugify(g.Key),
                ProductCount = g.Count()
            })
            .OrderBy(x => x.Name)
            .ToList();

        var minRatingFilter = new List<OpcionFiltroResponse>
    {
        new() { Name = "4+", Tagname = "4-plus", ProductCount = atracciones.Count(x => x.TotalResenias > 0) },
        new() { Name = "3+", Tagname = "3-plus", ProductCount = atracciones.Count(x => x.TotalResenias > 0) }
    };

        return new FiltrosDisponiblesResponse
        {
            DestinationFilters = destinationFilters,
            TypeFilters = typeFilters,
            LabelFilters = Array.Empty<OpcionFiltroResponse>(),
            MinRatingFilter = minRatingFilter,
            TimeOfDayFilters = Array.Empty<OpcionFiltroResponse>(),
            SupportedLanguageFilters = Array.Empty<OpcionFiltroResponse>(),
            UfiFilters = new[]
            {
            new OpcionFiltroResponse
            {
                Name = ciudad,
                Tagname = Slugify(ciudad),
                ProductCount = atracciones.Count
            }
        }
        };
    }

    private static IReadOnlyCollection<string> InferirTipos(AtraccionDataModel model)
    {
        var tipos = new List<string>();

        if (model.IncluyeTransporte)
            tipos.Add("Con transporte");

        if (model.IncluyeAcompaniante)
            tipos.Add("Con acompañante");

        if (model.DuracionMinutos.HasValue)
        {
            if (model.DuracionMinutos.Value <= 120)
                tipos.Add("Corta duración");
            else
                tipos.Add("Larga duración");
        }

        if (tipos.Count == 0)
            tipos.Add("General");

        return tipos;
    }

    private static string Slugify(string value)
    {
        return value
            .Trim()
            .ToLowerInvariant()
            .Replace(" ", "-");
    }
}
