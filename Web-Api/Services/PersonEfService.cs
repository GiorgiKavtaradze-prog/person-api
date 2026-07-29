using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.Extensions;
using WebApi.Models;
using WebApi.Services.Interfaces;

namespace WebApi.Services;

public sealed class PersonEfService : IPersonService
{
    private readonly AppDbContext _context;

    public PersonEfService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<PersonDto>> GetPagedAsync(PersonFilter filter, CancellationToken cancellationToken)
    {
        var query = _context.People.AsQueryable();

        if (filter.MinSalary.HasValue)
        {
            query = query.Where(p => p.Salary >= filter.MinSalary.Value);
        }

        if (filter.MaxSalary.HasValue)
        {
            query = query.Where(p => p.Salary <= filter.MaxSalary.Value);
        }

        query = ApplyCityFilter(query, filter.City);

        var page = Math.Max(filter.Page, 1);
        var pageSize = Math.Clamp(filter.PageSize, 1, 200);
        var totalCount = await query.CountAsync(cancellationToken);

        var people = await query
            .OrderBy(person => person.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = people.ToDtos();
        return PagedResult.Create(dtos, page, pageSize, totalCount);
    }

    public async Task<PersonDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var person = await _context.People.FindAsync([id], cancellationToken);
        return person?.ToDto();
    }

    public async Task<IReadOnlyList<PersonDto>> FilterAsync(PersonFilter filter, CancellationToken cancellationToken)
    {
        var query = _context.People.AsQueryable();

        if (filter.MinSalary.HasValue)
        {
            query = query.Where(p => p.Salary >= filter.MinSalary.Value);
        }

        if (filter.MaxSalary.HasValue)
        {
            query = query.Where(p => p.Salary <= filter.MaxSalary.Value);
        }

        query = ApplyCityFilter(query, filter.City);

        var people = await query.ToListAsync(cancellationToken);
        return people.ToDtos();
    }

    public async Task<PersonDto> AddAsync(PersonCreateDto dto, CancellationToken cancellationToken)
    {
        var person = dto.ToEntity();
        _context.People.Add(person);
        await _context.SaveChangesAsync(cancellationToken);
        return person.ToDto();
    }

    public async Task<PersonDto?> UpdateAsync(int id, PersonUpdateDto dto, CancellationToken cancellationToken)
    {
        var person = await _context.People.FindAsync([id], cancellationToken);
        if (person is null)
        {
            return null;
        }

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

        await _context.SaveChangesAsync(cancellationToken);
        return person.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var person = await _context.People.FindAsync([id], cancellationToken);
        if (person is null)
        {
            return false;
        }

        _context.People.Remove(person);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static IQueryable<Person> ApplyCityFilter(IQueryable<Person> query, string? city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return query;
        }

        var normalizedCity = city.Trim();
        return query.Where(person => person.Address.City == normalizedCity);
    }
}