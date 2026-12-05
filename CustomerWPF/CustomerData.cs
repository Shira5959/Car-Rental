using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerWPF
{
    public static class CustomerData
    {
        public static List<CustomerDTO> Customers { get; } = new()
        {
            new CustomerDTO { CustomerId = 1, FirstName = "Sara", LastName = "Cohen", IdNumber = "123456789", PhoneNumber = "050-1234567", Email = "sara@mail.com", LicenseNumber = "1111111", RentalsCount = 1 },
            new CustomerDTO { CustomerId = 2, FirstName = "Rivka", LastName = "Levi", IdNumber = "987654321", PhoneNumber = "052-7654321", Email = "rivka@mail.com", LicenseNumber = "2222222", RentalsCount = 0 }
        };
    }
}