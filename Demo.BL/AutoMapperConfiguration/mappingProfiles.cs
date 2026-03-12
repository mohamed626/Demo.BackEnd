using AutoMapper;
using Demo.BL.DTOs;
using Demo.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.BL.AutoMapperConfiguration
{
    public class mappingProfiles:Profile
    {
        public mappingProfiles() 
        {
            CreateMap<PropertType, PropertyTypeDTO>().ReverseMap();

            CreateMap<Property, PropertyDTO>().ReverseMap();
        }
    }
}
