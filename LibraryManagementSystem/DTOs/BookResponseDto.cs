namespace LibraryManagementSystem.Dtos
{
    public class BookResponseDto
    {
        public int BookID { get; set; }                 // match your entity
        public string BookName { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public List<string> Categories { get; set; } = new();
    }
}
