using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class ImagenAtraccionDataModel
{
    public int ImagenId { get; set; }
    public int AtraccionId { get; set; }
    public bool EsPrincipal { get; set; }
    public int Orden { get; set; }
    public DateTime FechaIngreso { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public ImagenDataModel? Imagen { get; set; }
}
