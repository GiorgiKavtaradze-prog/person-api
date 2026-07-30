using WebApi.Data;
using WebApi.DTOs;
using WebApi.Extensions;
using WebApi.Models;
using WebApi.Services.Interfaces;

namespace WebApi.Services;

public sealed class PersonEfService(AppDbContext context) : IPersonService
{
    private static readonly Func<AppDbContext, int, Task<Person?>> GetByIdQuery =
        EF.CompileAsyncQuery(
            (AppDbContext ctx, int id) =>
                ctx.People.FirstOrDefault(p => p.Id == id));

    public async Task<PagedResult<PersonDto>> GetPagedAsync(PersonFilter filter, CancellationToken cancellationToken)
    {
        var query = context.People.AsNoTracking();

        if (filter.MinSalary.HasValue)
            query = query.Where(p => p.Salary >= filter.MinSalary.Value);

        if (filter.MaxSalary.HasValue)
            query = query.Where(p => p.Salary <= filter.MaxSalary.Value);

        query = ApplyCityFilter(query, filter.City);

        var page = Math.Max(filter.Page ?? 1, 1);
        var pageSize = Math.Clamp(filter.PageSize ?? 20, 1, 200);

        var totalCount = await query.CountAsync(cancellationToken);

        var people = await query
            .OrderBy(person => person.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult.Create(people.ToDtos(), page, pageSize, totalCount);
    }

    public async Task<PersonDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var person = await GetByIdQuery(context, id);
        return person?.ToDto();
    }

    public async Task<PersonDto> AddAsync(PersonCreateDto dto, CancellationToken cancellationToken)
    {
        var person = dto.ToEntity();
        context.People.Add(person);
        await context.SaveChangesAsync(cancellationToken);
        return person.ToDto();
    }

    public async Task<PersonDto?> UpdateAsync(int id, PersonUpdateDto dto, CancellationToken cancellationToken)
    {
        var person = await GetByIdQuery(context, id);
        if (person is null)
            return null;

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

        await context.SaveChangesAsync(cancellationToken);
        return person.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var person = await GetByIdQuery(context, id);
        if (person is null)
            return false;

        context.People.Remove(person);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static IQueryable<Person> ApplyCityFilter(IQueryable<Person> query, string? city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return query;

        return query.Where(person => person.Address.City == city.Trim());
    }
}