using AutoMapper;
using LibraryApiTest.Data;
using LibraryManagementAPIDemo.Controllers;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Mappers;
using LibraryManagementAPIDemo.Middleware;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LibraryApiTest.ControllerTest
{
    public class AuthorContollerTest
    {
        private readonly IMapper _mapper;

        public AuthorContollerTest()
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
        public async Task GetAllAuthorTest_200StatusCode()
        {
            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(i => i.GetAuthors(pagingModelMock, null)).ReturnsAsync(await AuthorMockData.GetAllAuthor());

            AuthorController authorController = new AuthorController(authorRepositoryMock.Object, _mapper);

            var data = await authorController.GetAuthors(pagingModelMock, null);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);
        }
        [Fact]
        public async Task GetAllAuthorTest_404StatusCode_DataEmpty()
        {
            var authorRepositoryMock = new Mock<IAuthorRepository>();
            //authorRepositoryMock.Setup(i => i.GetAuthors(pagingModelMock, null)).ReturnsAsync(await AuthorMockData.GetEmptyAuthor());
            authorRepositoryMock.Setup(i => i.GetAuthors(pagingModelMock, null)).ReturnsAsync(new List<Author>());

            AuthorController authorController = new AuthorController(authorRepositoryMock.Object, _mapper);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() => authorController.GetAuthors(pagingModelMock, null));

            Assert.Equal("Authors data is empty", exception.Message);

            //var data = await authorController.GetAuthors(pagingModelMock, null);
            //var result = data as ObjectResult;
            //Assert.Equal(404, result.StatusCode);
        }
        [Fact]
        public async Task GetAuthorByIdTest_200StatusCode()
        {
            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(i => i.GetAuthorById(1)).ReturnsAsync((await AuthorMockData.GetAllAuthor())[0]);

            AuthorController authorController = new AuthorController(authorRepositoryMock.Object, _mapper);

            var data = await authorController.GetAuthorById(1);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);
        }
        [Fact]
        public async Task GetAuthorByIdTest_404StatusCode()
        {
            var authorRepositoryMock = new Mock<IAuthorRepository>();
           // authorRepositoryMock.Setup(i => i.GetAuthorById(3)).ReturnsAsync((await AuthorMockData.GetAllAuthor())[0]);
            authorRepositoryMock.Setup(i => i.GetAuthorById(1)).ReturnsAsync((Author)null);


            AuthorController authorController = new AuthorController(authorRepositoryMock.Object, _mapper);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() => authorController.GetAuthorById(1));

            // Assert
            Assert.Equal("Author Not Found", exception.Message);

        }
        [Fact]
        public async Task AddAuthorTest()
        {
            // Arrange
            AddAuthorDto addAuthorDto = new AddAuthorDto
            {
                FirstName = "Ram",
                LastName = "Das",
                Nationality = "Indian"
            };

            //Author author = new Author
            //{
            //    Id = 1,
            //    Name = "Ram Das",
            //    Nationality = "Indian"
            //};

            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(i => i.AddAuthor(It.IsAny<Author>())).Returns(Task.CompletedTask);

            //var mapperMock = new Mock<IMapper>();
            //mapperMock.Setup(m => m.Map<Author>(addAuthorDto)).Returns(author);
            //AuthorController authorController = new AuthorController(authorRepositoryMock.Object, mapperMock.Object);
            AuthorController authorController = new AuthorController(authorRepositoryMock.Object, _mapper);

            var data = await authorController.AddAuthor(addAuthorDto);
            var result = data as NoContentResult;

            Assert.NotNull(result);
            Assert.Equal(204, result.StatusCode);
        }
        [Fact]
        public async Task UpdateAuthorTest_204StatusCode_AuthorExists()
        {
            UpdateAuthorDto updateAuthorDto = new UpdateAuthorDto
            {
                Id = 2,
                FirstName = "Ram",
                LastName = "Das",
                Nationality = "Indian"
            };

            //var existAuthor = new Author
            //{
            //    Id = 1,
            //    Name = "Ram Das",
            //    Nationality = "Indian"
            //};

            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(i => i.GetAuthorById(updateAuthorDto.Id)).ReturnsAsync((await AuthorMockData.GetAllAuthor())[0]);
            //authorRepositoryMock.Setup(i => i.GetAuthorById(1)).ReturnsAsync(existAuthor);
            authorRepositoryMock.Setup(i => i.UpdateAuthor(It.IsAny<Author>())).Returns(Task.CompletedTask);

            var authorController = new AuthorController(authorRepositoryMock.Object, _mapper);

            var data = await authorController.UpdateAuthor(updateAuthorDto);
            var result = data as NoContentResult;

            Assert.NotNull(result);
            Assert.Equal(204, result.StatusCode);
        }

        [Fact]
        public async Task UpdateAuthorTest_400StatusCode_AuthorNotExists()
        {
            // Arrange
            UpdateAuthorDto updateAuthorDto = new UpdateAuthorDto
            {
                Id = 1,
                FirstName = "Ram",
                LastName = "Das",
                Nationality = "Indian"
            };

            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(i => i.GetAuthorById(updateAuthorDto.Id)).ReturnsAsync((Author)null);
            //authorRepositoryMock.Setup(i => i.GetAuthorById(1)).ReturnsAsync((await AuthorMockData.GetAllAuthor())[0]); //wrong 
            authorRepositoryMock.Setup(i => i.UpdateAuthor(It.IsAny<Author>())).Returns(Task.CompletedTask);

            var authorController = new AuthorController(authorRepositoryMock.Object, _mapper);

            var exception = await Assert.ThrowsAsync<BadRequestException>(() =>  authorController.UpdateAuthor(updateAuthorDto));

            Assert.Equal("Author was not Found", exception.Message);
        }
      


    }
}
