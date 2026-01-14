namespace BusinessLayer.QueryObjects.Manufacturer
{
    public class ManufacturerFilterDTO
    {
        public string? SearchTerm { get; set; }
        public bool OnlyActive { get; set; } = true;
    }
}
