using AutoMapper;
using DTO;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.MappingProfiles
{
    internal class CustomerMappingProfile : Profile
    {
        public CustomerMappingProfile()
        {
            CreateMap<CustomerDTO, Customer>()
                .ForMember(dest => dest.Phone,
                    opt => opt.MapFrom(src => src.PhoneNumber));

            CreateMap<Customer, CustomerDTO>()
                .ForMember(dest => dest.PhoneNumber,
                    opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.RentalsCount,
                    opt => opt.MapFrom(src => src.Rentals.Count()));
        }
    }
}