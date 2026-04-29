using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class CategoriaAtraccionDataModel
{
    public int CategoriaId { get; set; }
    public int AtraccionId { get; set; }
    public DateTime FechaIngreso { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public CategoriaDataModel? Categoria { get; set; }
}
