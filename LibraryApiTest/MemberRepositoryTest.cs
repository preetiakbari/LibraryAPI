using AutoMapper;
using LibraryApiTest.Data;
using LibraryManagementAPIDemo.Controllers;
using LibraryManagementAPIDemo.Dtos;
using LibraryManagementAPIDemo.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LibraryApiTest
{
    public class MemberRepositoryTest
    {
        PagingModel pagingModel = new PagingModel()
        {
            PageNumber = 1,
            PageSize = 10,
        };

        [Fact]
        public async void GetAllMember()
        {
            var memberRepositoryMock = new Mock<IMemberRepository>();
            memberRepositoryMock.Setup(i => i.GetMembers(pagingModel, null)).ReturnsAsync(await MemberData.GetAllMember());

            MemberController memberController = new MemberController(memberRepositoryMock.Object, new Mock<IMapper>().Object);

            var data = await memberController.GetMembers(pagingModel, null);
            var result = data as ObjectResult;

            Assert.Equal(200, result.StatusCode);

        }

        //[Fact]
        //public async void GetMemberById()
        //{
        //    var memberRepositoryMock = new Mock<IMemberRepository>();
        //    memberRepositoryMock.Setup(i => i.GetMemberById(1)).Returns(await MemberData.GetAllMember());
        //}


    }
}