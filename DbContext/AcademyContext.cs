using collections_app_2.Models;
using System.Collections.Generic;

namespace collections_app_2.DbContext
{
    public class AcademyContext
    {
        public ICollection<Student> InitStudents()
        {
            return new List<Student>
            {
                new Student { Id = 1, Name = "Ivan Petrenko", Books = new List<Book>() },
                new Student { Id = 2, Name = "Olena Shevchenko", Books = new List<Book>() },
                new Student { Id = 3, Name = "Andrii Kovalenko", Books = new List<Book>() },
                new Student { Id = 4, Name = "Maria Bondarenko", Books = new List<Book>() },
                new Student { Id = 5, Name = "Dmytro Tkachenko", Books = new List<Book>() }
            };
        }

        public ICollection<Book> InitBooks()
        {
            return new List<Book>
            {
                new Book { Id = 1, Title = "C# Fundamentals", Author = "Andrew Troelsen", StudentId = 1 },
                new Book { Id = 2, Title = "ASP.NET Core Guide", Author = "Adam Freeman", StudentId = 1 },

                new Book { Id = 3, Title = "Clean Code", Author = "Robert C. Martin", StudentId = 0 }, 
                new Book { Id = 4, Title = "Design Patterns", Author = "Erich Gamma", StudentId = 0 }, 

                new Book { Id = 5, Title = "Entity Framework Core", Author = "Julie Lerman", StudentId = 3 },
                new Book { Id = 6, Title = "LINQ in Action", Author = "Fabrice Marguerie", StudentId = 3 },

                new Book { Id = 7, Title = "JavaScript: The Good Parts", Author = "Douglas Crockford", StudentId = 4 },
                new Book { Id = 8, Title = "You Don't Know JS", Author = "Kyle Simpson", StudentId = 4 },

                new Book { Id = 9, Title = "SQL Server Basics", Author = "Itzik Ben-Gan", StudentId = 5 },
                new Book { Id = 10, Title = "Algorithms in C#", Author = "Robert Sedgewick", StudentId = 5 },

                new Book { Id = 11, Title = "Python Basics", Author = "Guido van Rossum", StudentId = 0 }, 
                new Book { Id = 12, Title = "Java Essentials", Author = "James Gosling", StudentId = 0 } 
            };
        }
    }
}