using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Entity;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApplication1.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employees, EmployeeDto>();

            CreateMap<Employees, UpdateStatusDto>();

            CreateMap<CreateEmployeeDto, Employees>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false));
        }
    }
}