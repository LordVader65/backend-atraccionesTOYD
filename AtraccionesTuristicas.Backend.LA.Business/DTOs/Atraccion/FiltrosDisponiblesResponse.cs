using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion;

public class FiltrosDisponiblesResponse
{
    public IReadOnlyCollection<OpcionFiltroResponse> DestinationFilters { get; set; } = Array.Empty<OpcionFiltroResponse>();
    public IReadOnlyCollection<OpcionFiltroResponse> TypeFilters { get; set; } = Array.Empty<OpcionFiltroResponse>();
    public IReadOnlyCollection<OpcionFiltroResponse> LabelFilters { get; set; } = Array.Empty<OpcionFiltroResponse>();
    public IReadOnlyCollection<OpcionFiltroResponse> MinRatingFilter { get; set; } = Array.Empty<OpcionFiltroResponse>();
    public IReadOnlyCollection<OpcionFiltroResponse> TimeOfDayFilters { get; set; } = Array.Empty<OpcionFiltroResponse>();
    public IReadOnlyCollection<OpcionFiltroResponse> SupportedLanguageFilters { get; set; } = Array.Empty<OpcionFiltroResponse>();
    public IReadOnlyCollection<OpcionFiltroResponse> UfiFilters { get; set; } = Array.Empty<OpcionFiltroResponse>();
}

public class OpcionFiltroResponse
{
    public string Name { get; set; } = null!;
    public string Tagname { get; set; } = null!;
    public int ProductCount { get; set; }
}
