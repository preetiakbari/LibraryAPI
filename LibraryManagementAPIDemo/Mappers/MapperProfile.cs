using AutoMapper;
using LibraryManagementAPIDemo.Dtos.AddDtos;
using LibraryManagementAPIDemo.Dtos.GetDtos;
using LibraryManagementAPIDemo.Dtos.UpdateDtos;
using LibraryManagementAPIDemo.Models;

namespace LibraryManagementAPIDemo.Mappers
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<Member, GetMemberDto>().ReverseMap();
            CreateMap<AddMemberDto, Member>().ReverseMap();
            CreateMap<UpdateMemberDto, Member>().ReverseMap();

            CreateMap<Author, GetAuthorDto>().ReverseMap();
            CreateMap<AddAuthorDto, Author>().ReverseMap()
                .AfterMap((entity, dto) =>
                {
                    entity.Name = dto.FirstName + " " + dto.LastName;
                });
            CreateMap<UpdateAuthorDto, Author>().ReverseMap();

            CreateMap<Book, GetBookDto>().ReverseMap();
            CreateMap<AddBookDto, Book>().ReverseMap();
            CreateMap<UpdateBookDto, Book>().ReverseMap();

            CreateMap<Genre, GetGenreDto>().ReverseMap();
            CreateMap<AddGenreDto, Genre>().ReverseMap();
            CreateMap<UpdateBookDto, Book>().ReverseMap();

            CreateMap<Borrowing, GetBorrowingDto>().ReverseMap();
            CreateMap<AddBorrowingDto, Borrowing>().ReverseMap();
            CreateMap<UpdateBorrowingDto, Borrowing>().ReverseMap();

            CreateMap<Penalty, GetPenaltyDto>().ReverseMap();
            CreateMap<AddPenaltyDto, Penalty>().ReverseMap();
            CreateMap<UpdatePenaltyDto, Penalty>().ReverseMap();

        }
    }
}
