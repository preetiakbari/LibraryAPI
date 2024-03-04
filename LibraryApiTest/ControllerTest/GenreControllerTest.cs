using AutoMapper;
using LibraryApiTest.Data;
using LibraryManagementAPIDemo.Controllers;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Mappers;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LibraryApiTest.ControllerTest
{
    public class GenreControllerTest
    {
        private readonly IMapper _mapper;
        public GenreControllerTest()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(mc =>
                {
                    mc.AddProfile(new MapperProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }
        }
        PagingModel pagingModelMock = new PagingModel()
        {
            PageNumber = 1,
            PageSize = 10,
        };
        [Fact]
        public async Task GetAllGenresTest_200StatusCode()
        {
            var genreRepositoryMock = new Mock<IGenreRepository>();
            genreRepositoryMock.Setup(i => i.GetGenres(pagingModelMock, null)).ReturnsAsync(await GenreMockData.GetAllGenre());

            GenreController genreController = new GenreController(genreRepositoryMock.Object, _mapper);

            var data = await genreController.GetGenres(pagingModelMock, null);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);

        }

        [Fact]
        public async Task GetGenreByIdTest_200StatusCode()
        {
            var genreRepositoryMock = new Mock<IGenreRepository>();
            genreRepositoryMock.Setup(i => i.GetGenreById(1)).ReturnsAsync((await GenreMockData.GetAllGenre())[0]);

            GenreController genreController = new GenreController(genreRepositoryMock.Object, _mapper);

            var data = await genreController.GetGenreById(1);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);
        }

        [Fact]
        public async Task AddGenreTest()
        {
            // Arrange
            AddGenreDto addGenreDto = new AddGenreDto
            {
                Name = "Educational"
            };

            Genre genre = new Genre
            {
                Id = 1,
                Name = "Educational"
            };

            var genreRepositoryMock = new Mock<IGenreRepository>();
            //genreRepositoryMock.Setup(i => i.AddGenre(It.IsAny<Genre>()))
            //             .Callback<Genre>(m =>
            //             {
            //                 Assert.Equal(addGenreDto.Name, m.Name);
            //             });
            genreRepositoryMock.Setup(i => i.AddGenre(genre));
            

            //var mapperMock = new Mock<IMapper>();
            //mapperMock.Setup(m => m.Map<Genre>(addGenreDto)).Returns(genre);

            GenreController genreController = new GenreController(genreRepositoryMock.Object, _mapper);

            var data = await genreController.AddGenre(addGenreDto);
            var result = data as StatusCodeResult;

            Assert.NotNull(result);
            Assert.Equal(204, result.StatusCode);
        }


        [Fact]
        public async Task UpdateGenreTest()
        {
            UpdateGenreDto updateGenreDto = new UpdateGenreDto
            {
                Id = 1,
                Name = "Educational"
            };

            Genre genre = new Genre
            {
                Id = 1,
                Name = "Educational"
            };

            var genreRepositoryMock = new Mock<IGenreRepository>();
            genreRepositoryMock.Setup(i => i.UpdateGenre(It.IsAny<Genre>())).Returns(Task.CompletedTask); 

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<Genre>(updateGenreDto)).Returns(genre);

            GenreController genreController = new GenreController(genreRepositoryMock.Object, mapperMock.Object);

            var data = await genreController.UpdateGenre(updateGenreDto);
            var result = data as NoContentResult;

            Assert.NotNull(data);
            Assert.Equal(204, result.StatusCode);
        }

    }

}

