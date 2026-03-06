using collections_app_2.DbContext;
using collections_app_2.Service;

namespace collections_app_2
{
    public class Program
    {
        static void Main(string[] args)
        {
            AcademyService academyService = new AcademyService(new AcademyContext());

            Console.WriteLine("*****A->Z*****");
            academyService.ReadBooks();

            Console.WriteLine("*****Z->A*****");
            academyService.ReadBookReverse();

            var books = academyService.GetArrayWithoutBooksInStudents();

            foreach (var book in books)
            {
                Console.WriteLine(book);
            }

            Console.ReadKey();
        }
    }
}