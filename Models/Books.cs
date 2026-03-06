namespace collections_app_2.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public int StudentId { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Title: {Title}, Author: {Author}, StudentId: {StudentId}";
        }
    }
}