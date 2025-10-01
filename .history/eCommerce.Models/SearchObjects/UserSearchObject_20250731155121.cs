using System;

namespace eCommerce.Models.SearchObjects;

public class UserSearchObject
{
    public string? FirstNameGTE { get; set; }
    public string? LastNameGTE { get; set; }
    public string? Email { get; set; }
    public string? Username { get; set; }
}
