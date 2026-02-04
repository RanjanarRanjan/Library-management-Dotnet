namespace LibraryManagementSystem.Dtos
{
    public class BookDto
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int TotalCopies { get; set; }

        //  Category IDs from frontend
        public List<int> CategoryIds { get; set; } = new();
    }
}
