using AutoMapper;
using Library.PL.ViewModels;

namespace Library.PL.Helper;

public class BookProfile : Profile
{
    public BookProfile()
    {
        CreateMap<Book, BookViewModel>().ReverseMap();
    }
}