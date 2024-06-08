using AutoMapper;
using Blog.Entities.DTOs;
using Blog.Entities.Entities;

namespace Blog.Business.Mapping;

public class MapProfile: Profile
{
    public MapProfile()
    {
        CreateMap<Slider, SliderForDetailDto>().ReverseMap();
        CreateMap<Slider, SliderForPostDto>().ReverseMap();
        CreateMap<Slider, SliderForUpdateDto>().ReverseMap();
        CreateMap<Contact, ContactForPostDto>().ReverseMap();
        CreateMap<Contact, ContactForUpdateDto>().ReverseMap();
        CreateMap<Category, CategotyForDetailDto>().ReverseMap();
        CreateMap<Category, CategoryForPostDto>().ReverseMap();
        CreateMap<Category, CategoryForUpdateDto>().ReverseMap();
        CreateMap<About, AboutForDetailDto>().ReverseMap();
        CreateMap<About, AboutForPostDto>().ReverseMap();
        CreateMap<About, AboutForUpdateDto>().ReverseMap();
        CreateMap<User, UserRegisterDto>().ReverseMap();
        CreateMap<Article, ArticleForPostDto>().ReverseMap();
        CreateMap<Article, ArticleForDetailDto>().ReverseMap();
        CreateMap<Comment, CommentForPostDto>().ReverseMap();
        CreateMap<Comment, CommentForDetailDto>().ReverseMap();
    }
}