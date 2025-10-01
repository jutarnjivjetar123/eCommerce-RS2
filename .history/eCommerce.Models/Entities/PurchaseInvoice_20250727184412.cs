using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eCommerce.Models.Entities;

[Table("PurchaseInvoices")]
public class PurchaseInvoice
{
    [Key]
    public int PurchaseInvoiceId { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public 
}
