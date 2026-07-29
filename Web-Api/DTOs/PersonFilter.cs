namespace WebApi.DTOs
{
    public sealed record PersonFilter
    {
        public decimal? MinSalary { get; init; }

        public decimal? MaxSalary { get; init; }

        public string? City { get; init; }

        public int? Page { get; init; }

        public int? PageSize { get; init; }
    }
}
