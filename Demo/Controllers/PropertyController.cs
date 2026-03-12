using Demo.BL.Services;
using Demo.BL.DTOs;
using Microsoft.AspNetCore.Mvc;


namespace Demo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly PropertyBL _propertyBL;

        public PropertyController(PropertyBL propertyBL)
        {
            _propertyBL = propertyBL;
        }

        // GET: api/Property
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PropertyDTO>>> GetAll()
        {
            var properties = await _propertyBL.GetAllPropertiesAsync();
            return Ok(properties);
        }

        // GET: api/Property/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyDTO>> GetById(int id)
        {
            var property = await _propertyBL.GetPropertyByIdAsync(id);
            if (property == null) return NotFound();
            return Ok(property);
        }

        // POST: api/Property
        [HttpPost]
        public async Task<ActionResult> Create(PropertyDTO dto)
        {
            await _propertyBL.AddPropertyAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        // PUT: api/Property/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, PropertyDTO dto)
        {
            try
            {
                await _propertyBL.UpdatePropertyAsync(id, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Property/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _propertyBL.DeletePropertyAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}