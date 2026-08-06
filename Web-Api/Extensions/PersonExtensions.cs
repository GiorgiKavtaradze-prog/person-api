using WebApi.DTOs;
using WebApi.Models;

namespace WebApi.Extensions
{
    public static class PersonExtensions
    {
        public static PersonDto ToDto(this Person person)
        {
            return new PersonDto
            {
                Id = person.Id,
                CreateDate = person.CreateDate,
                Firstname = person.Firstname,
                Lastname = person.Lastname,
                JobPosition = person.JobPosition,
                Salary = person.Salary,
                WorkExperience = person.WorkExperience,
                Address = person.Address.ToDto()
            };
        }

        public static IReadOnlyList<PersonDto> ToDtos(this IEnumerable<Person> people)
        {
            return people.Select(p => p.ToDto()).ToList();
        }

        public static Person ToEntity(this PersonCreateDto dto, int userId)
        {
            return new Person
            {
                UserId = userId,
                CreateDate = DateTime.UtcNow,
                Firstname = dto.Firstname,
                Lastname = dto.Lastname,
                JobPosition = dto.JobPosition,
                Salary = dto.Salary,
                WorkExperience = dto.WorkExperience,
                Address = dto.Address.ToEntity()
            };
        }

        public static void ApplyTo(this PersonUpdateDto dto, Person person)
        {
            person.CreateDate = DateTime.UtcNow;
            person.Firstname = dto.Firstname;
            person.Lastname = dto.Lastname;
            person.JobPosition = dto.JobPosition;
            person.Salary = dto.Salary;
            person.WorkExperience = dto.WorkExperience;
            person.Address = new PersonAddress
            {
                Country = dto.Address.Country,
                City = dto.Address.City,
                HomeNumber = dto.Address.HomeNumber
            };
        }
    }
}