using Microsoft.EntityFrameworkCore;
using System.Runtime.ConstrainedExecution;

namespace myProject.Models
{
    public class CarType
    {
        public int CarTypeId { get; set; }
        public string Name { get; set; }

        [Precision(10, 2)]
        public decimal DailyPrice { get; set; }

        public List<Car> Cars { get; set; } = new();
    }
}