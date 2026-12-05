using AutoMapper;
using BLL.MappingProfiles;
using DTO;
using Entities;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CustomerBL
    {
        public IEnumerable<CustomerDTO> GetAllCustomers()
        {
            List<Customer>? entitiesList = new DAL.CustomerDAL().GetAll();
            if (entitiesList == null)
                return new List<CustomerDTO>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CustomerMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            var DTOs = entitiesList.Select(a => mapper.Map<CustomerDTO>(a));
            return DTOs;
        }

        public CustomerDTO? GetCustomerById(int id)
        {
            Customer? customer = new DAL.CustomerDAL().GetById(id);
            if (customer == null)
                return null;

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CustomerMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            return mapper.Map<CustomerDTO>(customer);
        }

        public bool AddCustomer(CustomerDTO dto)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CustomerMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            Customer customer = mapper.Map<Customer>(dto);
            return new DAL.CustomerDAL().AddCustomer(customer);
        }

        public bool UpdateCustomer(int id, CustomerDTO dto)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<CustomerMappingProfile>();
            }, NullLoggerFactory.Instance);

            IMapper mapper = config.CreateMapper();

            Customer customer = mapper.Map<Customer>(dto);
            return new DAL.CustomerDAL().UpdateCustomer(id, customer);
        }

        public bool DeleteCustomer(int id)
        {
            return new DAL.CustomerDAL().DeleteCustomer(id);
        }
    }
}