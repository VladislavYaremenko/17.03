using Books.Application.Commands.CreateCity;
using Books.Application.DTOs.CityDTOs;
using Books.Application.Queries.GetAllCities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace Books.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CityController(IMediator _mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllCitiesQuery());
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CityCreateDto dto)
        {
            var id = await _mediator.Send(new CreateCityCommand(dto.Name, dto.CountryId));
            return Ok(id);
        }
    }
}
