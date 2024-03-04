using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public class BorrowingControllerTest
    {
        private readonly IMapper _mapper;
        public BorrowingControllerTest()
        {
            if(_mapper == null)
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
        public async Task GetAllBorrowings_200StatusCode()
        {
            var borrowingRepositoryMock = new Mock<IBorrowingRepository>();
            borrowingRepositoryMock.Setup(i => i.GetBorrowing(null, null, pagingModelMock, null)).ReturnsAsync(await BorrowingMockData.GetBorrowings());

            BorrowingController borrowingController = new BorrowingController(borrowingRepositoryMock.Object, _mapper);

            var data = await borrowingController.GetBorrowing(pagingModelMock,null, null, null);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);
        }
        [Fact]
        public async Task GetBorrowingByIdTest_200StatusCode()
        {
            var borrowingRepositoryMock = new Mock<IBorrowingRepository>();
            borrowingRepositoryMock.Setup(i => i.GetBorrowingById(1)).ReturnsAsync((await BorrowingMockData.GetBorrowings())[0]);

            BorrowingController borrowingController = new BorrowingController(borrowingRepositoryMock.Object, _mapper);

            var data = await borrowingController.GetBorrowingById(1);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);
        }
        [Fact]
        public async Task AddBorrowingTest()
        {
            AddBorrowingDto addBorrowingDto = new AddBorrowingDto
            {
                BookId = 1,
                MemberId = 1,
                BorrowDate = DateTime.Now,
                ReturnDate = new DateTime(2024 - 12 - 22)
            };

            //Borrowing borrowing = (await BorrowingMockData.GetBorrowings())[0];
            Borrowing borreing = new Borrowing()
            {
                Id = 1,
                Book = new Book()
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
                },
                Member = new Member()
                {
                    Id = 1,
                    Name = "Preeti Akbari",
                    Address = "23, Main Street",
                    Email = "preeti92@gmail.com",
                    PhoneNumber = "4563319"
                },
                BorrowDate = DateTime.Now,
                ReturnDate = new DateTime(2024 - 11 - 20),
                IsReturned = false
            };

            var borrowingRepositoryMock = new Mock<IBorrowingRepository>();
            borrowingRepositoryMock.Setup(i => i.AddBorrowing(It.IsAny<Borrowing>()));

            BorrowingController borrowingController = new BorrowingController(borrowingRepositoryMock.Object, _mapper);

            var data = await borrowingController.AddBorrowing(addBorrowingDto);
            var result = data as NoContentResult;

            Assert.NotNull(result);
            Assert.Equal(204, result.StatusCode);
        }
        [Fact]
        public async Task UpdateBorrowingTest()
        {
            UpdateBorrowingDto updateBorrowingDto = new UpdateBorrowingDto
            {
                Id = 1,
                BookId = 1,
                MemberId = 1,
                BorrowDate = DateTime.Now,
                ReturnDate = new DateTime(2024 - 12 - 22),
                IsReturned = true
            };

            Borrowing borrowing = (await BorrowingMockData.GetBorrowings())[0];

            var borrowingRepositoryMock = new Mock<IBorrowingRepository>();
            borrowingRepositoryMock.Setup(i => i.UpdateBorrowing(It.IsAny<Borrowing>())).Returns(Task.CompletedTask); ;

            BorrowingController borrowingController = new BorrowingController(borrowingRepositoryMock.Object, _mapper);

            var data = await borrowingController.UpdateBorrowing(updateBorrowingDto);
            var result = data as NoContentResult;

            Assert.NotNull(data);
            Assert.Equal(204, result.StatusCode);
        }
    }
}
