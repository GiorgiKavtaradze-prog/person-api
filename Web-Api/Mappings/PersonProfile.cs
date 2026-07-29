using AutoMapper;
using WebApi.DTOs;
using WebApi.Models;

namespace WebApi.Mappings
{
    public class PersonProfile : Profile
    {
        public PersonProfile()
        {
            CreateMap<Person, PersonDto>();
            CreateMap<PersonCreateDto, Person>();
            CreateMap<PersonUpdateDto, Person>();
            CreateMap<PersonAddress, PersonAddressDto>();
            CreateMap<PersonAddressCreateDto, PersonAddress>();
        }
    }
}