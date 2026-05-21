using System.Collections.Generic;

public interface ILibraryService
{
    void AddBook(Book book);
    List<Book> GetBooks();
    Book? GetBook(int id);
    void UpdateBook(Book book);
    void DeleteBook(int id);
}