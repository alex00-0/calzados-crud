using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DbModel.demoDb;

[Table("calzado")]
[Index("IdTipo", Name = "fk_calzado_tipo")]
public partial class Calzado
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("id_tipo")]
    public int IdTipo { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("marca")]
    [StringLength(100)]
    public string? Marca { get; set; }

    [Column("talla")]
    [StringLength(10)]
    public string? Talla { get; set; }

    [Column("color")]
    [StringLength(50)]
    public string? Color { get; set; }

    [Column("precio", TypeName = "decimal(10,2)")]
    public decimal? Precio { get; set; }

    [Column("user_create")]
    public int UserCreate { get; set; }

    [Column("user_update")]
    public int? UserUpdate { get; set; }

    [Column("date_created", TypeName = "timestamp")]
    public DateTime? DateCreated { get; set; }

    [Column("date_update", TypeName = "timestamp")]
    public DateTime? DateUpdate { get; set; }

    [ForeignKey("IdTipo")]
    [InverseProperty("Calzado")]
    public virtual CalzadoTipo IdTipoNavigation { get; set; } = null!;
}