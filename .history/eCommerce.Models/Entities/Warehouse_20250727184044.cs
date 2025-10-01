using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Identity.Client;

namespace eCommerce.Models.Entities;

[Table("Warehouses")]
public class Warehouse
{
    [Key]
    public int WarehouseId { get; set; }

    [Required, MaxLength(]
}
