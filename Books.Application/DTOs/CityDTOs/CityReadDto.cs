using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.DTOs.CityDTOs
{
    public class CityReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string CountryName { get; set; } = null!;
    }
}
