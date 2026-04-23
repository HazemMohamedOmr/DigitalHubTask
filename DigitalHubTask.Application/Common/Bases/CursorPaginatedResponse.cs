namespace DigitalHubTask.Application.Common.Bases
{
    public class CursorPaginatedResponse<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public string? NextCursor { get; set; }
        public bool HasMore { get; set; }
        public int TotalCount { get; set; }
    }
}
