namespace api.Helpers
{
    public class QueryObject
    {
        public string? Symbol { get; set; }
        public string? CompanyName { get; set; }

        public StockSortBy? SortBy { get; set; }
        public bool IsDescending { get; set; } = false; // default ascending

        public int PageNumber { get; set; } = 1; // default page number
        public int PageSize { get; set; } = 5; // default page size
    }
}
