using AutoMapper;

namespace Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Producto, ProductResponse>().ReverseMap();
            //CreateMap<Event, EventResponse>()
            //    .ForMember(dest => dest.EventId, opt => opt.MapFrom(src => src.Id))
            //    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
