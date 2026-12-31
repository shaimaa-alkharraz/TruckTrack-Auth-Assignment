namespace TruckTrack.Core.DTOs
{
    public class CustomerListQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
        public string SortBy { get; set; } = "name";
        public string SortDir { get; set; } = "asc";
    }
}