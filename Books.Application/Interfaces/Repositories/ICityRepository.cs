using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Books.Domain.Entities;
namespace Books.Application.Interfaces.Repositories
{
    public interface ICityRepository
    {
        Task<int> CreateAsync(CityEntity city);
        Task<List<CityEntity>> GetAllAsync();
        Task<CityEntity?> GetByIdAsync(int id);
        Task UpdateAsync(CityEntity city);
        Task DeleteAsync(int id);
    }
}
