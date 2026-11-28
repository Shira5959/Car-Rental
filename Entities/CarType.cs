using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class CarType
    {
        public int CarTypeId { get; set; }
        public string Name { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal DailyPrice { get; set; }

        public List<Car> Cars { get; set; } = new();
    }
}