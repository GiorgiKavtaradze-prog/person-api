namespace WebApi.DTOs;

public interface IPersonDto
{
    string Firstname { get; }

    string Lastname { get; }

    string JobPosition { get; }

    decimal Salary { get; }

    double WorkExperience { get; }

    PersonAddressCreateDto Address { get; }
}