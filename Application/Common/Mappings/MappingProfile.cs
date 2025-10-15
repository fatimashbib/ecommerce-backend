using Application.Departments.Dtos;
using Application.Items.Dtos;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Department mappings
            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.Items.Count(i => i.IsActive)));

            CreateMap<Department, DepartmentDetailDto>()
                .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.Items.Count(i => i.IsActive)));

            CreateMap<Item, DepartmentItemDto>();

            // Item mappings
            CreateMap<Item, ItemDto>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name));

            CreateMap<Item, ItemDetailDto>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dest => dest.DepartmentDescription, opt => opt.MapFrom(src => src.Department.Description));
        }
    }
}