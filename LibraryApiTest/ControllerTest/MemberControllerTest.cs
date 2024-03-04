using AutoMapper;
using LibraryApiTest.Data;
using LibraryManagementAPIDemo.Controllers;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LibraryApiTest.ControllerTest
{
    public class MemberControllerTest
    {


        PagingModel pagingModelMock = new PagingModel()
        {
            PageNumber = 1,
            PageSize = 10,
        };
        [Fact]
        public async void GetAllMemberTest_200StatusCode()
        {
            var memberRepositoryMock = new Mock<IMemberRepository>();
            memberRepositoryMock.Setup(i => i.GetMembers(pagingModelMock, null)).ReturnsAsync(await MemberMockData.GetAllMember());

            MemberController memberController = new MemberController(memberRepositoryMock.Object, new Mock<IMapper>().Object);

            var data = await memberController.GetMembers(pagingModelMock, null);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);

        }

        [Fact]
        public async void GetMemberByIdTest_200StatusCode()
        {
            var memberRepositoryMock = new Mock<IMemberRepository>();
            memberRepositoryMock.Setup(i => i.GetMemberById(1)).ReturnsAsync((await MemberMockData.GetAllMember())[0]);

            MemberController memberController = new MemberController(memberRepositoryMock.Object, new Mock<IMapper>().Object);

            var data = await memberController.GetMemberById(1);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);

        }

        [Fact]
        public async Task AddMemberTest()
        {
            // Arrange
            AddMemberDto addMemberDto = new AddMemberDto
            {
                FirstName = "Preeti",
                LastName = "Akbari",
                Address = "23, Main Street",
                Email = "preeti6552@gmail.com",
                PhoneNumber = "9847621547"
            };

            Member member = new Member
            {
                Id = 1,
                Name = "Preeti Akbari",
                Address = "23, Main Street",
                Email = "preeti6552@gmail.com",
                PhoneNumber = "9847621547"
            };

            var memberRepositoryMock = new Mock<IMemberRepository>();
            memberRepositoryMock.Setup(i => i.AddMember(It.IsAny<Member>()))
                         .Callback<Member>(m =>
                         {
                             Assert.Equal(addMemberDto.FirstName + " " + addMemberDto.LastName, m.Name);
                             Assert.Equal(addMemberDto.Address, m.Address);
                             Assert.Equal(addMemberDto.Email, m.Email);
                             Assert.Equal(addMemberDto.PhoneNumber, m.PhoneNumber);
                         });

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<Member>(addMemberDto)).Returns(member);

            MemberController memberController = new MemberController(memberRepositoryMock.Object, mapperMock.Object);

            var data = await memberController.AddMember(addMemberDto);
            var result = data as StatusCodeResult;

            Assert.NotNull(result);
            Assert.Equal(204, result.StatusCode);
        }


        [Fact]
        public async Task UpdateMemberTest()
        {
            UpdateMemberDto memberDto = new UpdateMemberDto
            {
                Id = 1,
                FirstName = "Preeti",
                LastName = "Akbari",
                Address = "23, Main Street",
                Email = "preeti6552@gmail.com",
                PhoneNumber = "7896789364"
            };
            Member member = new Member
            {
                Id = 1,
                Name = "Preeti Akbari",
                Address = "23, Main Street",
                Email = "preeti6552@gmail.com",
                PhoneNumber = "7896789364"
            };

            var memberRepositoryMock = new Mock<IMemberRepository>();
            memberRepositoryMock.Setup(i => i.UpdateMember(It.IsAny<Member>())).Returns(Task.CompletedTask); ;

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<Member>(memberDto)).Returns(member);

            MemberController memberController = new MemberController(memberRepositoryMock.Object, mapperMock.Object);

            var data = await memberController.UpdateMember(memberDto);
            var result = data as NoContentResult;

            Assert.NotNull(data);
            Assert.Equal(204, result.StatusCode);
        }

    }
}