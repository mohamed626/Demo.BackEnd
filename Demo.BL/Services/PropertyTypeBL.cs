using Demo.BL.DTOs;
using Demo.Domain.Entites;
using Demo.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.BL.Services
{
    public class PropertyTypeBL
    {
        private readonly IGenericRepository<PropertType> propertyTypeRepo;

        public PropertyTypeBL(IGenericRepository<PropertType> propertyTypeRepo)
        {
            this.propertyTypeRepo = propertyTypeRepo;
        }


        public async Task<IEnumerable<PropertType>> GetAllPropertyTypeAsync()
        {
            return await propertyTypeRepo.GetAllAsync();
        }
    }
}
