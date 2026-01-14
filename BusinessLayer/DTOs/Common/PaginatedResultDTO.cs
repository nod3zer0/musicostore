namespace BusinessLayer.DTOs.Common
{
    public class PaginatedResultDTO<T>
    {
        public required IReadOnlyList<T> Items { get; init; }
        public required int Page { get; init; }
        public required int PageSize { get; init; }
        public required int TotalPages { get; init; }
        public required int TotalCount { get; init; }
    }
}
