using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eCommerce.Models.Entities;

[Table("UnitOfMeasures")]
public class UnitOfMeasure
{
    [Key]
    public int UnitOfMeasureId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    public virtual private int myVar;
    public int MyProperty
    {
        get => myVar;
        set => myVar = value;
    }
}
