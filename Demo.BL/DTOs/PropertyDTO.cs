using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.BL.DTOs
{
    public class PropertyDTO
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string description { get; set; }
        public int PropertTypeId { get; set; }

        public PropertyTypeDTO? PropertType { get; set; }
    }
}
