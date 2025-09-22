using AutoMapper;
using MVC_Learning.Dto;
using MVC_Learning.Models;


namespace MVC_Learning.Auto_Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            CreateMap<ProductEntity,ProductDto>().ReverseMap();
        }
    }
}
