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
        CreateMap<Category, CategoryForPostDto>().ReverseMap()
        .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
        .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
        .ForMember(dest => dest.ParentCategoryId, opt => opt.MapFrom(src => src.ParentCategoryId))
        .ForMember(dest => dest.ParentCategoryId, opt => opt.MapFrom(src => src.ParentCategoryId))
        .ForMember(dest => dest.Order, opt => opt.MapFrom(src => src.Order));
        CreateMap<Category, CategoryForUpdateDto>().ReverseMap();
        CreateMap<About, AboutForDetailDto>().ReverseMap();
        CreateMap<About, AboutForPostDto>().ReverseMap();
        CreateMap<About, AboutForUpdateDto>().ReverseMap();
        CreateMap<User, UserRegisterDto>().ReverseMap();
        CreateMap<Article, ArticleForPostDto>().ReverseMap()
        .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
        .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
        .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
        .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
        .ForMember(dest => dest.ThumbnailImageUrl, opt => opt.MapFrom(src => src.ThumbnailUmageUrl))
        .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
        .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId));
    }
}