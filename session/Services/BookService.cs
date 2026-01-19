using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using session.Models;

namespace session.Services
{
    public class BookService : IBookService
    {
        private readonly string filePath = "books.txt";
        private List<Book> books;

        public BookService()
        {
            books = LoadFromFile();

            if (!books.Any())
            {
                books = new List<Book>
                {
                     new Book { Id = 1, Title = "Война и мир", Author = "Толстой", Year = 1869, Genre = "Роман" },
                     new Book { Id = 2, Title = "Преступление и наказание", Author = "Достоевский", Year = 1866, Genre = "Роман" },
                     new Book { Id = 3, Title = "Мастер и Маргарита", Author = "Булгаков", Year = 1967, Genre = "Роман" }
                 };

                SaveToFile();
            }
        }

        public List<Book> GetAll()
        {
            books = LoadFromFile();
            return books;
        }

        public Book GetById(int id)
        {
            return books.FirstOrDefault(b => b.Id == id);
        }

        public void Add(Book book)
        {
            book.Id = books.Any() ? books.Max(b => b.Id) + 1 : 1;
            books.Add(book);
            SaveToFile();
        }

        public void Update(Book book)
        {
            var existing = GetById(book.Id);
            if (existing == null) return;

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Year = book.Year;
            existing.Genre = book.Genre;

            SaveToFile();
        }

        public void Delete(int id)
        {
            books.RemoveAll(b => b.Id == id);
            SaveToFile();
        }

        private List<Book> LoadFromFile()
        {
            if (!File.Exists(filePath))
                return new List<Book>();

            return File.ReadAllLines(filePath)
                .Select(line =>
                {
                    var parts = line.Split(';');
                    return new Book
                    {
                        Id = int.Parse(parts[0]),
                        Title = parts[1],
                        Author = parts[2],
                        Year = int.Parse(parts[3]),
                        Genre = parts[4]
                    };
                })
                .ToList();
        }

        private void SaveToFile()
        {
            File.WriteAllLines(
                filePath,
                books.Select(b =>
                    $"{b.Id};{b.Title};{b.Author};{b.Year};{b.Genre}")
            );
        }
        public List<Book> SortByYear()
        {
            return books
                .OrderBy(b => b.Year)
                .ToList();
        }
    }
}
