using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Books.Domain.Entities;
using Books.Application.Interfaces.Repositories;
using Books.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace Books.Infrastructure.Repositories
{
    public class CityRepository : ICityRepository
    {
        private readonly LibraryDbContext _context;

        public CityRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(CityEntity city)
        {
            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();
            return city.Id;
        }

        public async Task<List<CityEntity>> GetAllAsync()
        {
            return await _context.Cities
                .Include(x => x.Country)
                .ToListAsync();
        }

        public async Task<CityEntity?> GetByIdAsync(int id)
        {
            return await _context.Cities
                .Include(x => x.Country)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(CityEntity city)
        {
            _context.Cities.Update(city);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var city = await _context.Cities.FindAsync(id);

            if (city != null)
            {
                _context.Cities.Remove(city);
                await _context.SaveChangesAsync();
            }
        }
    }
}
