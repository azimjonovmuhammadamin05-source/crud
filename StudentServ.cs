using Npgsql;
using System.Collections.Generic;

public class BookService : ILibraryService
{
    private readonly string connectionString;

    public BookService(string connString)
    {
        connectionString = connString;
    }

    public void AddBook(Book book)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var query = $"INSERT INTO books (name, pages) VALUES ('{book.title}', {book.publication_year})";
        var command = new NpgsqlCommand(query, connection);
        var res = command.ExecuteNonQuery();
        if (res == 0)
        {
            System.Console.WriteLine("Ошибка при добавлении книги!");
        }
        else
        {
            System.Console.WriteLine("Книга успешно добавлена!");
        }
    }
    public List<Book> GetBooks()
    {
        var books = new List<Book>();
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var query = "SELECT * FROM books";
        var command = new NpgsqlCommand(query, connection);
        var reader = command.ExecuteReader();

        while (reader.Read())
        {
            books.Add(new Book
            {
                Id = (int)reader["id"],
                title = reader["name"]?.ToString() ?? string.Empty,
                publication_year = (int)reader["pages"]
            });
        }

        if (books.Count == 0)
            System.Console.WriteLine("Книги не найдены!");
        else
            System.Console.WriteLine($"Найдено {books.Count} книг.");

        return books;
    }

    public Book? GetBook(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var query = $"SELECT * FROM books WHERE id = {id}";
        var command = new NpgsqlCommand(query, connection);
        var reader = command.ExecuteReader();

        if (reader.Read())
        {
            var book = new Book
            {
                Id = (int)reader["id"],
                title = reader["name"]?.ToString() ,
                publication_year = (int)reader["pages"]
            };
            System.Console.WriteLine("Книга найдена!");
            return book;
        }
        else
        {
            System.Console.WriteLine("Книга не найдена!");
            return null;
        }
    }

    public void UpdateBook(Book book)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var query = $"UPDATE books SET name = '{book.title}', pages = {book.publication_year} WHERE id = {book.Id}";
        var command = new NpgsqlCommand(query, connection);
        var res = command.ExecuteNonQuery();

        if (res == 0)
            System.Console.WriteLine("Ошибка при обновлении книги!");
        else
            System.Console.WriteLine("Книга успешно обновлена!");
    }

    public void DeleteBook(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var query = $"DELETE FROM books WHERE id = {id}";
        var command = new NpgsqlCommand(query, connection);
        var res = command.ExecuteNonQuery();

        if (res == 0)
            System.Console.WriteLine("Ошибка при удалении книги!");
        else
            System.Console.WriteLine("Книга успешно удалена!");
    }
}