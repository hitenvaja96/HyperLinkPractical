using AutoMapper;
using HyperLinkPractical.Models;
using HyperLinkPractical.Utils;

namespace HyperLinkPractical.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Api1ContactDto, Contact>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => TransformationUtil.StringToBool(src.Status)))
                .ForMember(dest => dest.JobTitle, opt => opt.Ignore())
                .ForMember(dest => dest.IsMember, opt => opt.Ignore());

            CreateMap<Api2ContactDto, Contact>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.EmailAddress))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.IsMember, opt => opt.Ignore());

            CreateMap<Contact, ContactGridDto>()
                .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.IsActive ? "Active" : "Inactive"))
                .ForMember(dest => dest.IsMember, opt => opt.MapFrom(src => src.IsMember ? "Yes" : "No"));
        }
    }
}
