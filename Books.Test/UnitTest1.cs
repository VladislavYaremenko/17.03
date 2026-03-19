using Moq;
using AutoMapper;
using Books.Application.Services;
using Books.Application.Interfaces.Repositories;
using Books.Application.Mapping;
using Books.Domain.Entities;

namespace Books.Tests
{
    public class GenreServiceTests
    {
        private readonly GenreService _service;
        private readonly Mock<IGenreRepository> _repositoryMock;

        public GenreServiceTests()
        {
            _repositoryMock = new Mock<IGenreRepository>();
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<GenreProfile>();
            });
            var mapper = config.CreateMapper();
            _service = new GenreService(_repositoryMock.Object, mapper);
        }
        [Fact]
        public async Task GetAllGenresAsync_ReturnsGenres()
        {
            var genres = new List<GenreEntity>
            {
                new GenreEntity { Id = 1, Title = "Fantasy" },
                new GenreEntity { Id = 2, Title = "Drama" }
            };
            _repositoryMock
                .Setup(x => x.GetAllGenreAsync())
                .ReturnsAsync(genres);
            var result = await _service.GetAllGenresAsync();
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }
        [Fact]
        public async Task GetGenreByIdAsync_ReturnsGenre()
        {
            var genre = new GenreEntity
            {
                Id = 1,
                Title = "Horror",
                Books = new List<BookEntity>
                {
                    new BookEntity { Id = 10 },
                    new BookEntity { Id = 20 }
                }
            };
            _repositoryMock
                .Setup(x => x.GetGenreByIdAsync(1))
                .ReturnsAsync(genre);
            var result = await _service.GetGenreByIdAsync(1);
            Assert.NotNull(result);
            Assert.Equal("Horror", result.Title);
            Assert.Equal(2, result.BooksId.Count);
        }
    }
}