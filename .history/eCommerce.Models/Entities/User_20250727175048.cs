using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Identity.Client;

namespace eCommerce.Models.Entities;

[Table("Users")]
public class User
{
    [Key]
    public int UserId { get; set; }
    public string
}
