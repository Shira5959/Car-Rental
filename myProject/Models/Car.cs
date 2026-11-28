namespace myProject.Models
{
    public class Car
    {
        public int CarId { get; set; }
        public string LicensePlate { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; } = true;

        public int CarTypeId { get; set; }
        public CarType CarType { get; set; }

        public List<Rental> Rentals { get; set; } = new();
    }
}