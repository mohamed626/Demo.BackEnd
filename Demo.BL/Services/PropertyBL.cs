using AutoMapper;
using Demo.BL.DTOs;
using Demo.Domain.Entites;
using Demo.Domain.Interfaces;

namespace Demo.BL.Services
{
    public class PropertyBL
    {
        private readonly IGenericRepository<Property> propertyRepo;
        private readonly IMapper _mapper;

        public PropertyBL(IGenericRepository<Property> propertyRepo, IMapper mapper )
        {
            this.propertyRepo = propertyRepo;
            this._mapper = mapper;
        }

        public async Task<IEnumerable<PropertyDTO>> GetAllPropertiesAsync()
        {
            var properties = await propertyRepo.GetAllAsync(e=>e.PropertType);
            return _mapper.Map<IEnumerable<PropertyDTO>>(properties);
        }

        // Get property by Id
        public async Task<PropertyDTO> GetPropertyByIdAsync(int id)
        {
            var property = await propertyRepo.GetByIdAsync(id);
            return property == null ? null : _mapper.Map<PropertyDTO>(property);
        }

        // Add new property
        public async Task AddPropertyAsync(PropertyDTO dto)
        {
            var property = _mapper.Map<Property>(dto);
            await propertyRepo.AddAsync(property);
        }

        // Update existing property
        public async Task UpdatePropertyAsync(int id, PropertyDTO dto)
        {
            var property = await propertyRepo.GetByIdAsync(id);
            if (property == null) throw new Exception("Property not found");

            _mapper.Map(dto, property); // map dto values to existing entity
            propertyRepo.Update(property);
        }

        // Delete property
        public async Task DeletePropertyAsync(int id)
        {
            var property = await propertyRepo.GetByIdAsync(id);
            if (property == null) throw new Exception("Property not found");

            propertyRepo.Remove(property);
        }



    }
}
