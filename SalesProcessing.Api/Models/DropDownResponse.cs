namespace SalesProcessing.Api.Models
{
    public class DropDownResponse
    {
        public IEnumerable<DropDownResponseItem> Items { get; set; } = [];
    }

    public class DropDownResponseItem
    {
        public required string Key { get; set; }
        public required string Text { get; set; }
    }
}