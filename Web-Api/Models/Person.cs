using Microsoft.EntityFrameworkCore;

namespace WebApi.Models
{
    [Owned]
    public sealed record PersonAddress
    {
        public required string Country { get; init; }

        public required string City { get; init; }

        public required string HomeNumber { get; init; }
    }

    public sealed class Person
    {
        public int Id { get; set; }

        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        public required string Firstname { get; set; }

        public required string Lastname { get; set; }

        public required string JobPosition { get; set; }

        public required decimal Salary { get; set; }

        public required double WorkExperience { get; set; }

        public required PersonAddress Address { get; set; }
    }
}
