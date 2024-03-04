using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
using LibraryManagementAPIDemo.Mappers;

namespace LibraryApiTest.ControllerTest
{
    public class PenaltyControllerTest
    {
        private readonly IMapper _mapper;

        public PenaltyControllerTest()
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
        public async Task GetAllPenaltyTest_200StatusCode()
        {
            var penaltyRepositoryMock = new Mock<IPenaltyRepository>();
            penaltyRepositoryMock.Setup(i => i.GetPenalty(pagingModelMock, null)).ReturnsAsync(await PenaltyMockData.GetAllPenalty());

            PenaltyController penaltyController = new PenaltyController(penaltyRepositoryMock.Object, _mapper);

            var data = await penaltyController.GetAllPenalty(pagingModelMock, null);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);
        }

        [Fact]
        public async Task GetPenaltyByIdTest_200StatusCode()
        {
            var penaltyRepositoryMock = new Mock<IPenaltyRepository>();
            penaltyRepositoryMock.Setup(i => i.GetPenaltyById(1)).ReturnsAsync((await PenaltyMockData.GetAllPenalty())[0]);

            PenaltyController penaltyController = new PenaltyController(penaltyRepositoryMock.Object, _mapper);

            var data = await penaltyController.GetPenaltyById(1);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);
        }
        [Fact]
        public async Task AddPenaltyTest()
        {
            AddPenaltyDto addPenaltyDto = new AddPenaltyDto
            {
                BorrowingId = 1,
                Amount = 10,
                IssueDate = DateTime.Now,
                IsPaid = true,
                PaidDate = DateTime.Now,
            };

            Penalty penalty = (await PenaltyMockData.GetAllPenalty())[0];

            var penaltyRepositoryMock = new Mock<IPenaltyRepository>();
            penaltyRepositoryMock.Setup(i => i.AddPenalty(It.IsAny<Penalty>()));

            PenaltyController penaltyController = new PenaltyController(penaltyRepositoryMock.Object, _mapper);

            var data = await penaltyController.AddPenalty(addPenaltyDto);
            var result = data as NoContentResult;

            Assert.NotNull(result);
            Assert.Equal(204, result.StatusCode);
        }
        [Fact]
        public async Task UpdatePenaltyTest()
        {
            UpdatePenaltyDto updatePenaltyDto = new UpdatePenaltyDto
            {
                Id = 1,
                BorrowingId = 1,
                Amount = 10,
                IssueDate = DateTime.Now,
                IsPaid = true,
                PaidDate = DateTime.Now,
            };

            Penalty penalty = (await PenaltyMockData.GetAllPenalty())[0];

            var penaltyRepositoryMock = new Mock<IPenaltyRepository>();
            penaltyRepositoryMock.Setup(i => i.UpdatePenalty(It.IsAny<Penalty>())).Returns(Task.CompletedTask); ;

            PenaltyController penaltyController = new PenaltyController(penaltyRepositoryMock.Object, _mapper);

            var data = await penaltyController.UpdatePenalty(updatePenaltyDto);
            var result = data as NoContentResult;

            Assert.NotNull(data);
            Assert.Equal(204, result.StatusCode);
        }
    }
}
