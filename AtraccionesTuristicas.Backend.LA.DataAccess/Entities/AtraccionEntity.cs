using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class AtraccionEntity
{
    public int at_id { get; set; }
    public Guid at_guid { get; set; }
    public int des_id { get; set; }
    public string? at_num_establecimiento { get; set; }
    public string at_nombre { get; set; } = null!;
    public string at_descripcion_corta { get; set; } = null!;
    public string? at_descripcion { get; set; }
    public int at_total_resenias { get; set; }
    public decimal at_rating_promedio { get; set; }
    public string? at_direccion { get; set; }
    public int? at_duracion_minutos { get; set; }
    public string? at_punto_encuentro { get; set; }
    public decimal? at_precio_referencia { get; set; }
    public string at_moneda { get; set; } = null!;
    public bool at_incluye_acompaniante { get; set; }
    public bool at_incluye_transporte { get; set; }
    public bool at_disponible { get; set; }

    public DateTime at_fecha_ingreso { get; set; }
    public string at_usuario_ingreso { get; set; } = null!;
    public string at_ip_ingreso { get; set; } = null!;

    public DateTime? at_fecha_mod { get; set; }
    public string? at_usuario_mod { get; set; }
    public string? at_ip_mod { get; set; }

    public DateTime? at_fecha_eliminacion { get; set; }
    public string? at_usuario_eliminacion { get; set; }
    public string? at_ip_eliminacion { get; set; }

    public string at_estado { get; set; } = null!;
    public long at_row_version { get; set; }

    public DestinoEntity destino { get; set; } = null!;
    public ICollection<CategoriaAtraccionEntity> categoria_atracciones { get; set; } = new HashSet<CategoriaAtraccionEntity>();
    public ICollection<IdiomaAtraccionEntity> idioma_atracciones { get; set; } = new HashSet<IdiomaAtraccionEntity>();
    public ICollection<ImagenAtraccionEntity> imagen_atracciones { get; set; } = new HashSet<ImagenAtraccionEntity>();
    public ICollection<AtraccionIncluyeEntity> atraccion_incluyes { get; set; } = new HashSet<AtraccionIncluyeEntity>();
    public ICollection<TicketEntity> tickets { get; set; } = new HashSet<TicketEntity>();
    public ICollection<HorarioEntity> horarios { get; set; } = new HashSet<HorarioEntity>();
    public ICollection<ReseniaEntity> resenias { get; set; } = new HashSet<ReseniaEntity>();
}