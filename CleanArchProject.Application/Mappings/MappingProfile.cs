using AutoMapper;
using CleanArchProject.Domain.Entities;
using CleanArchProject.Application.DTOs;

namespace CleanArchProject.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ReverseMap()
            .ForMember(dest => dest.Stock, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.RowVersion, opt => opt.Ignore());
    }
}