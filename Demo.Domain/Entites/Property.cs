using System.ComponentModel.DataAnnotations;

namespace Demo.Domain.Entites
{

    public class Property
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string description { get; set; }

        public int PropertTypeId { get; set; }
        public PropertType PropertType { get; set; }

    }
}
