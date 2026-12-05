namespace Entities
{
    public class Car
    {
        public int CarId { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public bool IsAvailable { get; set; } = true;

        public int CarTypeId { get; set; }
        public CarType? CarType { get; set; }

        public List<Rental> Rentals { get; set; } = new();
    }
}