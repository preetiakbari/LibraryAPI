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
using LibraryManagementAPIDemo.Repository;
using LibraryManagementAPIDemo.Mappers;

namespace LibraryApiTest.ControllerTest
{
    public class BookControllerTest
    {
        private readonly IMapper _mapper;
        public BookControllerTest()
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
        public async Task GetAllBooksTest_200StatusCode()
        {
            var bookRepositoryMock = new Mock<IBookRepository>();
            bookRepositoryMock.Setup(i => i.GetBooks(pagingModelMock, null)).ReturnsAsync(await BookMockData.GetBooks());

            BookController bookController = new BookController(bookRepositoryMock.Object ,new Mock<IFileReadBytesRepository>().Object, _mapper);

            var data = await bookController.GetBooks(pagingModelMock, null);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);

        }

        [Fact]
        public async Task GetBookByIdTest_200StatusCode()
        {
            var bookRepositoryMock = new Mock<IBookRepository>();
            bookRepositoryMock.Setup(i => i.GetBookById(1)).ReturnsAsync((await BookMockData.GetBooks())[0]);

            BookController bookController = new BookController(bookRepositoryMock.Object, new Mock<IFileReadBytesRepository>().Object,_mapper);

            var data = await bookController.GetBookById(1);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);
        }
        [Fact]
        public async Task DownloadFileTestCase()
        {
            string url = "C:\\Users\\om\\source\\repos\\LibraryAPI\\LibraryManagementAPIDemo\\uploads\\Screenshot (45).png";
            string expectedBase64String = "dummyBase64String"; 

            var fileReadBytesRepositoryMock = new Mock<IFileReadBytesRepository>();
            fileReadBytesRepositoryMock.Setup(repo => repo.DownloadFile(url))
                                       .ReturnsAsync(expectedBase64String);


            var bookController = new BookController(
                new Mock<IBookRepository>().Object,
                fileReadBytesRepositoryMock.Object,
                _mapper
            );

            var result = await bookController.DownloadFile(url);

            Assert.NotNull(result);
            Assert.Equal(expectedBase64String, result);

        }
        [Fact]
        public async Task AddBookTest()
        {
            AddBookDto addBookDto = new AddBookDto
            {
                AuthorId = 1,
                GenreId = 1,
                Title = "Asp.Net Core",
                PublicationYear = "2011",
                ISBN = "3598956",
                TotalCopies = 10
            };

            Book book = new Book
            {
                Id = 1,
                Title = "Asp.Net Core",
                PublicationYear = "2011",
                ISBN = "3598956",
                TotalCopies = 10,
                BookImage = "C:\\Users\\om\\source\\repos\\LibraryAPI\\LibraryManagementAPIDemo\\uploads\\Screenshot (45).png",
                AvailableBook = "10",
                Author = new Author()
                {
                    Id = 1,
                    Name = "Ram Das",
                    Nationality = "Indian"
                },
                Genre = new Genre()
                {
                    Id = 1,
                    Name = "Educational"
                }
            };

            var bookRepositoryMock = new Mock<IBookRepository>();
            bookRepositoryMock.Setup(i => i.AddBook(book));

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<Book>(addBookDto)).Returns(book);

            BookController bookController = new BookController(bookRepositoryMock.Object, new Mock<IFileReadBytesRepository>().Object, new Mock<IMapper>().Object);

            var data = await bookController.AddBook(addBookDto);
            var result = data as StatusCodeResult;

            Assert.NotNull(result);
            Assert.Equal(204, result.StatusCode);
        }


        [Fact]
        public async Task UpdateBookTest()
        {
            UpdateBookDto updateBookDto = new UpdateBookDto
            {
                Id = 1,
                AuthorId = 1,
                GenreId = 1,
                Title = "Asp.Net Core",
                PublicationYear = "2011",
                ISBN = "3598956",
                TotalCopies = 10
            };

            Book book = new Book
            {
                Id = 1,
                Title = "Asp.Net Core",
                PublicationYear = "2011",
                ISBN = "3598956",
                TotalCopies = 10,
                BookImage = "C:\\Users\\om\\source\\repos\\LibraryAPI\\LibraryManagementAPIDemo\\uploads\\Screenshot (45).png",
                AvailableBook = "10",
                Author = new Author()
                {
                    Id = 1,
                    Name = "Ram Das",
                    Nationality = "Indian"
                },
                Genre = new Genre()
                {
                    Id = 1,
                    Name = "Educational"
                }
            };

            var bookRepositoryMock = new Mock<IBookRepository>();
            bookRepositoryMock.Setup(i => i.UpdateBook(It.IsAny<Book>())).Returns(Task.CompletedTask); ;

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<Book>(updateBookDto)).Returns(book);

            BookController bookController = new BookController(bookRepositoryMock.Object, new Mock<IFileReadBytesRepository>().Object, new Mock<IMapper>().Object);

            var data = await bookController.UpdateBook(updateBookDto);
            var result = data as NoContentResult;

            Assert.NotNull(data);
            Assert.Equal(204, result.StatusCode);
        }
    }
}
