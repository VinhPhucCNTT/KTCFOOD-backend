namespace Backend.Models;

using System.ComponentModel.DataAnnotations;

public class SupplierRequest
{
    public string Name { get; set; } = "";

    [Phone(ErrorMessage = "Invalid phone number")]
    public string? PhoneNumber { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string? Email { get; set; }
}