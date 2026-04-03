using AutoMapper;
using MyWebSite.Domain.Entities;
using MyWebSite.Models;

namespace MyWebSite.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Service, ServiceDto>().ReverseMap();
    }
}