using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CustomerDAL
    {
        public List<Customer>? GetAll()
        {
            try
            {
                using CarRentalContext ctx = new();
                return ctx.Customers.Include(c => c.Rentals).ToList();
            }
            catch
            {
                return null;
            }
        }

        public Customer? GetById(int id)
        {
            try
            {
                using CarRentalContext ctx = new();
                return ctx.Customers.Include(c => c.Rentals).FirstOrDefault(c => c.CustomerId == id);
            }
            catch
            {
                return null;
            }
        }

        public bool AddCustomer(Customer customer)
        {
            try
            {
                using CarRentalContext ctx = new();
                ctx.Customers.Add(customer);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateCustomer(int id, Customer updated)
        {
            try
            {
                using CarRentalContext ctx = new();
                Customer? customer = ctx.Customers.Find(id);
                if (customer == null)
                    return false;

                customer.FirstName = updated.FirstName;
                customer.LastName = updated.LastName;
                customer.IdNumber = updated.IdNumber;
                customer.Phone = updated.Phone;
                customer.Email = updated.Email;
                customer.LicenseNumber = updated.LicenseNumber;

                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteCustomer(int id)
        {
            try
            {
                using CarRentalContext ctx = new();
                Customer? customer = ctx.Customers.Find(id);
                if (customer == null)
                    return false;

                ctx.Customers.Remove(customer);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}