using System;

namespace eCommerce.Models;

public class UserRolesResponse
{
    public int UserRoleId { get; set; }

 
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; } = null;

 
    public int RoleId { get; set; }

    [ForeignKey(nameof(RoleId))]
    public Role? Role { get; set; } = null;

    [Column(TypeName = "datetime")]
    public DateTime DateOfChange { get; set; }
}
