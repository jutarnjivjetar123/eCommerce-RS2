using System;

namespace eCommerce.Models;

public class UserRolesResponse
{
    [Key]
    public int UserRoleId { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; } = null;

    [Required]
    public int RoleId { get; set; }

    [ForeignKey(nameof(RoleId))]
    public Role? Role { get; set; } = null;

    [Column(TypeName = "datetime")]
    public DateTime DateOfChange { get; set; }
}
