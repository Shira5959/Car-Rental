using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CustomerBL
    {
        public IEnumerable<Customer> GetAllCustomers()
        {
            return new DAL.CustomerDAL().GetAll();
        }

        public Customer GetCustomerById(int id)
        {
            return new DAL.CustomerDAL().GetById(id);
        }

        public bool AddCustomer(Customer customer)
        {
            return new DAL.CustomerDAL().AddCustomer(customer);
        }

        public bool UpdateCustomer(int id, Customer customer)
        {
            return new DAL.CustomerDAL().UpdateCustomer(id, customer);
        }

        public bool DeleteCustomer(int id)
        {
            return new DAL.CustomerDAL().DeleteCustomer(id);
        }
    }
}