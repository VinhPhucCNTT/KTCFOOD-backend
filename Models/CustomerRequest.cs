namespace Backend.Models;

using System.ComponentModel.DataAnnotations;

public class CustomerRequest
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";

    [Phone(ErrorMessage = "Invalid phone number")]
    public string Phone { get; set; } = "";
}