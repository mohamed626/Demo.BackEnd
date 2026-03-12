using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Demo.Domain.Entites
{
    public enum PropertTypeEnum
    {
        House=1,
        Apartment,
        Condo,
        Townhouse,
        Land
    }
    public class PropertType
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)] // ⚡ Prevent identity
        public int Id { get; set; }
        public string Type { get; set; }

    }
}
