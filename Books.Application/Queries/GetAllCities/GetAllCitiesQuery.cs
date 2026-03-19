using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Books.Application.DTOs.CityDTOs;
using MediatR;
namespace Books.Application.Queries.GetAllCities
{ 

    public record GetAllCitiesQuery() : IRequest<List<CityReadDto>>;
}
