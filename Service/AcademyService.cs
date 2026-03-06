using collections_app_2.DbContext;
using collections_app_2.Models;

namespace collections_app_2.Service
{
    public class AcademyService
    {
        public LinkedList<Student> Students { get; set; }
        public LinkedList<Book> Books { get; set; }

        private AcademyContext Context { get; set; }

        public AcademyService(AcademyContext context)
        {
            Context = context;
            Students = new LinkedList<Student>(context.InitStudents());
            Books = new LinkedList<Book>(context.InitBooks());
        }

        public void ReadBooks()
        {
            LinkedListNode<Book> current = Books.First;

            while (current != null)
            {
                Console.WriteLine(current.Value);
                current = current.Next;
            }
        }

        public void ReadBookReverse()
        {
            LinkedListNode<Book> current = Books.Last;

            while (current != null)
            {
                Console.WriteLine(current.Value);
                current = current.Previous;
            }
        }

        public void ReadStudents()
        {
            foreach (var student in Students)
            {
                Console.WriteLine(student);
            }
        }
        public Book[] GetArrayWithoutBooksInStudents()
        {
            //Створити новий масив книг без книг студента з вказаним Id.

            Book[] books_result = new Book[0];

            foreach (var book in Books)
            {
                bool hasBook = false;

                foreach (var student in Students)
                {
                    if (student.Books != null && student.Books.Contains(book))
                    {
                        hasBook = true;
                        break;
                    }
                }

                if (!hasBook)
                {
                    Array.Resize(ref books_result, books_result.Length + 1);
                    books_result[books_result.Length - 1] = book;
                }
            }

            return books_result;
        }
    }
}