using AutoMapper;
using LibraryApiTest.Data;
using LibraryManagementAPIDemo.Controllers;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApiTest.ControllerTest
{
    public class AuthorContollerTest
    {

        PagingModel pagingModelMock = new PagingModel()
        {
            PageNumber = 1,
            PageSize = 10,
        };
        [Fact]
        public async void GetAllAuthorTest_200StatusCode()
        {
            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(i => i.GetAuthors(pagingModelMock, null)).ReturnsAsync(await AuthorMockData.GetAllAuthor());

            AuthorController authorController = new AuthorController(authorRepositoryMock.Object, new Mock<IMapper>().Object);

            var data = await authorController.GetAuthors(pagingModelMock, null);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);

        }

        [Fact]
        public async void GetAuthorByIdTest_200StatusCode()
        {
            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(i => i.GetAuthorById(1)).ReturnsAsync((await AuthorMockData.GetAllAuthor())[0]);

            AuthorController authorController = new AuthorController(authorRepositoryMock.Object, new Mock<IMapper>().Object);

            var data = await authorController.GetAuthorById(1);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);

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

            Author author = new Author
            {
                Id = 1,
                Name = "Ram Das",
                Nationality = "Indian"
            };

            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(i => i.AddAuthor(It.IsAny<Author>()))
                         .Callback<Author>(m =>
                         {
                             Assert.Equal(addAuthorDto.FirstName+" "+addAuthorDto.LastName, m.Name);
                             Assert.Equal(addAuthorDto.Nationality, m.Nationality);
                         });

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<Author>(addAuthorDto)).Returns(author);

            AuthorController authorController = new AuthorController(authorRepositoryMock.Object, mapperMock.Object);

            var data = await authorController.AddAuthor(addAuthorDto);
            var result = data as StatusCodeResult;

            Assert.NotNull(result);
            Assert.Equal(204, result.StatusCode);
        }


        [Fact]
        public async Task UpdateAuthorTest()
        {
            UpdateAuthorDto updateAuthorDto = new UpdateAuthorDto
            {
                Id = 1,
                FirstName = "Ram",
                LastName = "Das",
                Nationality = "Indian"
            };

            Author author = new Author
            {
                Id = 1,
                Name = "Ram Das",
                Nationality = "Indian"
            };

            var authorRepositoryMock = new Mock<IAuthorRepository>();
            authorRepositoryMock.Setup(i => i.UpdateAuthor(It.IsAny<Author>())).Returns(Task.CompletedTask); ;

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<Author>(updateAuthorDto)).Returns(author);

            AuthorController authorController = new AuthorController(authorRepositoryMock.Object, mapperMock.Object);

            var data = await authorController.UpdateAuthor(updateAuthorDto);
            var result = data as NoContentResult;

            Assert.NotNull(data);
            Assert.Equal(204, result.StatusCode);
        }
    }
}
