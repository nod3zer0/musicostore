namespace BusinessLayer.DTOs.Address;

public class AddressUpdateDTO
{
    public string Street { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public int PostCode { get; set; }
    public string State { get; set; } = string.Empty;
}