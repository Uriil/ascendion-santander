using AutoMapper;
using Santander.TestTask.Application.Common.Dto;
using Santander.TestTask.Domain.Entities;
using Santander.TestTask.Infrastructure.Services.HackerNewsService;

namespace Santander.TestTask.Infrastructure.Mappings;

public class HackerNewsProfile : Profile
{
    public HackerNewsProfile()
    {
        CreateMap<HackerNewsItemResponse, HackerNewsItem>()
            .ForMember(dest => dest.HackerNewsId,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Comments,
                opt => opt.MapFrom(src => string.Join(", ", src.Kids)))
            .ForMember(dest => dest.CommentsCount,
                opt => opt.MapFrom(src => src.Descendants))
            .ForMember(dest => dest.Time,
                opt => opt.MapFrom(src => DateTimeOffset.FromUnixTimeSeconds(src.Time)));
    }
}
