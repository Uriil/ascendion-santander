using Santander.TestTask.Application.Common.Dto;
using Santander.TestTask.Domain.Entities;

namespace Santander.TestTask.Application.Common.Mappings;

public class HackerNewsProfile : Profile
{
    public HackerNewsProfile()
    {
        CreateMap<HackerNewsItem, HackerNewsItemDto>()
            .ForMember(dest => dest.CommentCount,
                opt => opt.MapFrom(src => src.CommentsCount))
            .ForMember(dest => dest.Uri,
                opt => opt.MapFrom(src => src.Url))
            .ForMember(dest => dest.PostedBy,
                opt => opt.MapFrom(src => src.By));
    }
}
