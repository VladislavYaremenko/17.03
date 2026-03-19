using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
namespace Books.Application.Commands.CreateCity
{
    public record CreateCityCommand(string Name, int CountryId) : IRequest<int>;
}
