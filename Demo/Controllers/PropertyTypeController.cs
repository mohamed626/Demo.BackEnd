using Demo.BL.DTOs;
using Demo.BL.Services;
using Demo.Domain.Entites;
using Microsoft.AspNetCore.Mvc;

namespace Demo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyTypeController : ControllerBase
    {
        private readonly PropertyTypeBL propertyTypeBL;

        public PropertyTypeController(PropertyTypeBL propertyTypeBL)
        {
            this.propertyTypeBL = propertyTypeBL;
        }

        // GET: api/PropertyType
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PropertType>>> GetAll()
        {
            var propertyType = await propertyTypeBL.GetAllPropertyTypeAsync();
            return Ok(propertyType);
        }

    }
}
