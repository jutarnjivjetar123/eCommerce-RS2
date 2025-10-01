using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eCommerce.Models.Entities;

[Table("Roles")]
public class Role
{

    [Key]
    public int RoleId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
        public virtual ICollection<KorisniciUloge> KorisniciUloges { get; set; } = new List<KorisniciUloge>();

}
