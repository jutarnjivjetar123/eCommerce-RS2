using System;

namespace eCommerce.Models.Requests;

public class UserInsertRequest
{


    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; } = null;

    public string? PhoneNumber { get; set; } = null;

    public string Username { get; set; } = string.Empty;
    public string Password { get; set; }
    public string PasswordConfirmation { get; set; }

    
    public bool? Status { get; set; } = true;
}
