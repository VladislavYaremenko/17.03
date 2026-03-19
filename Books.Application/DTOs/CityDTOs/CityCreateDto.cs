using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.DTOs.CityDTOs
{
    public class CityCreateDto
    {
        public string Name { get; set; } = null!;
        public int CountryId { get; set; }
    }
}
