namespace collections_app_2.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Book>? Books { get; set; }

        public override string ToString()
        {
            string result = $"Id: {Id}, Name: {Name}";

            foreach (var book in Books)
            {
                result += "\n" + book;
            }

            return result;
        }
    }
}