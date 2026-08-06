namespace WebApi.DTOs
{
    public sealed record PersonUpdateDto : IPersonDto
    {
        public DateTime CreateDate { get; init; }

        public required string Firstname { get; init; }

        public required string Lastname { get; init; }

        public required string JobPosition { get; init; }

        public decimal Salary { get; init; }

        public double WorkExperience { get; init; }

        public required PersonAddressCreateDto Address { get; init; }
    }
}