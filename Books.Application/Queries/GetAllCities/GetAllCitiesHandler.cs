using Books.Application.DTOs.CityDTOs;
using Books.Application.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Queries.GetAllCities
{
    public class GetAllCitiesHandler : IRequestHandler<GetAllCitiesQuery, List<CityReadDto>>
    {
        private readonly ICityRepository _repository;

        public GetAllCitiesHandler(ICityRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CityReadDto>> Handle(GetAllCitiesQuery request, CancellationToken cancellationToken)
        {
            var cities = await _repository.GetAllAsync();

            return cities.Select(x => new CityReadDto
            {
                Id = x.Id,
                Name = x.Name,
                CountryName = x.Country.Name
            }).ToList();
        }
    }
}
