using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Responses;
using WebApi.Services.Interfaces;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/person")]
[Produces("application/json")]
public sealed class PersonController(IPersonService personService) : ControllerBase
{
    [HttpGet]
    [ResponseCache(Duration = 60, VaryByQueryKeys = ["*"])]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PersonDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<PersonDto>>>> GetPeople(
        [FromQuery] PersonFilter filter,
        CancellationToken ct)
    {
        var paged = await personService.GetPagedAsync(filter, ct);
        return Ok(ApiResponse.Ok(paged));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<PersonDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PersonDto>>> GetPersonById(int id, CancellationToken ct)
    {
        var person = await personService.GetByIdAsync(id, ct);
        if (person is null)
            return NotFound(ApiResponse.Fail<PersonDto>($"Person with id {id} not found"));

        return Ok(ApiResponse.Ok(person));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PersonDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PersonDto>>> CreatePerson(
        [FromBody] PersonCreateDto person,
        CancellationToken ct)
    {
        var created = await personService.AddAsync(person, ct);

        return CreatedAtAction(
            nameof(GetPersonById),
            new { id = created.Id },
            ApiResponse.Ok(created, "Person created successfully"));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<PersonDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PersonDto>>> UpdatePerson(
        int id,
        [FromBody] PersonUpdateDto person,
        CancellationToken ct)
    {
        var updated = await personService.UpdateAsync(id, person, ct);
        if (updated is null)
            return NotFound(ApiResponse.Fail<PersonDto>($"Person with id {id} not found"));

        return Ok(ApiResponse.Ok(updated, "Person updated successfully"));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> DeletePerson(int id, CancellationToken ct)
    {
        if (id <= 0)
            return BadRequest(ApiResponse.Fail<object>(
                "Invalid person identifier.",
                [$"'id' must be a positive integer. Received: {id}."]));

        var deleted = await personService.DeleteAsync(id, ct);

        var message = deleted
            ? $"Person {id} was deleted successfully."
            : $"Person {id} no longer exists — nothing to delete. The resource is already in the desired state.";

        return Ok(ApiResponse.Ok<object>(null, message));
    }
}