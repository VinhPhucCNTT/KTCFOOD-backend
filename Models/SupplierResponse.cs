namespace Backend.Models;

using Backend.Entities;

public class SupplierResponse(Supplier supplier)
{
    public int Id { get; set; } = supplier.Id;
    public string Name { get; set; } = supplier.Name;
    public string? PhoneNumber { get; set; } = supplier.PhoneNumber;
    public string? Email { get; set; } = supplier.Email;
}