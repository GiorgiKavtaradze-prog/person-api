using FluentValidation;
using WebApi.DTOs;

namespace WebApi.Validators
{
    public sealed class PersonUpdateDtoValidator : AbstractValidator<PersonUpdateDto>
    {
public PersonUpdateDtoValidator()
        {
            RuleFor(x => x.Firstname)
                .NotEmpty().WithMessage("Firstname is required")
                .MaximumLength(50).WithMessage("Firstname must not exceed 50 characters");

            RuleFor(x => x.Lastname)
                .NotEmpty().WithMessage("Lastname is required")
                .MaximumLength(50).WithMessage("Lastname must not exceed 50 characters");

            RuleFor(x => x.JobPosition)
                .NotEmpty().WithMessage("JobPosition is required")
                .MaximumLength(50).WithMessage("JobPosition must not exceed 50 characters");

            RuleFor(x => x.Salary)
                .InclusiveBetween(0m, 100000m).WithMessage("Salary must be between 0 and 100000");

            RuleFor(x => x.WorkExperience)
                .GreaterThanOrEqualTo(0).WithMessage("WorkExperience must be greater than or equal to 0");

            RuleFor(x => x.Address)
                .NotNull().WithMessage("Address is required")
                .SetValidator(new PersonAddressCreateDtoValidator());
        }
    }
}
