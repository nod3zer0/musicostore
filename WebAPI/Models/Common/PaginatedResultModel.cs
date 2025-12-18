namespace MusicoStore.Models.Common
{
    public class PaginatedResultModel<T>
    {
        public required IReadOnlyList<T> Items { get; set; }
        public required int Page { get; set; }
        public required int PageSize { get; set; }
        public required int TotalPages { get; set; }
        public required int TotalCount { get; set; }
    }
}