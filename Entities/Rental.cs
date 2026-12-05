using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class Rental
    {
        public int RentalId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int CarId { get; set; }
        public Car? Car { get; set; }
    }
}