using System;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Idioma;

public sealed class IdiomaResponse
{
    public int IdiomaId { get; set; }
    public Guid IdiomaGuid { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string Estado { get; set; } = null!;
}
