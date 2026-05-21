using System;

class Program
{
    static void Main(string[] args)
    {
        string connString = "Host=localhost;Port=5432;Database=library_db;Username=postgres;Password=1234";

        ILibraryService libraryService = new BookService(connString);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Меню:");
            Console.WriteLine("1 - Добавить книгу");
            Console.WriteLine("2 - Показать все книги");
            Console.WriteLine("3 - Показать книгу по id");
            Console.WriteLine("4 - Обновить книгу");
            Console.WriteLine("5 - Удалить книгу");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите действие (цифра): ");
            var key = Console.ReadKey(true);
            Console.WriteLine();

            if (key.KeyChar == '0')
                break;

            switch (key.KeyChar)
            {
                case '1':
                    AddBookInteractive(libraryService);
                    break;
                case '2':
                    ListBooks(libraryService);
                    break;
                case '3':
                    ShowBookById(libraryService);
                    break;
                case '4':
                    UpdateBookInteractive(libraryService);
                    break;
                case '5':
                    DeleteBookInteractive(libraryService);
                    break;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу, чтобы продолжить...");
            Console.ReadKey(true);
        }
    }

    static void AddBookInteractive(ILibraryService svc)
    {
        Console.Write("Введите название книги: ");
        var title = Console.ReadLine() ?? string.Empty;
        Console.Write("Введите количество страниц: ");
        if (!int.TryParse(Console.ReadLine(), out var pages))
        {
            Console.WriteLine("Неверное количество страниц.");
            return;
        }

        var book = new Book { title = title, publication_year = pages };
        svc.AddBook(book);
    }

    static void ListBooks(ILibraryService svc)
    {
        var books = svc.GetBooks();
        Console.WriteLine("Список книг:");
        foreach (var b in books)
        {
            Console.WriteLine($"{b.Id} {b.title} {b.publication_year}");
        }
    }

    static void ShowBookById(ILibraryService svc)
    {
        Console.Write("Введите id: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Неверный id.");
            return;
        }

        var b = svc.GetBook(id);
        if (b == null)
            Console.WriteLine("Книга не найдена.");
        else
            Console.WriteLine($"{b.Id} {b.title} {b.publication_year}");
    }

    static void UpdateBookInteractive(ILibraryService svc)
    {
        Console.Write("Введите id книги для обновления: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Неверный id.");
            return;
        }

        var b = svc.GetBook(id);
        if (b == null)
        {
            Console.WriteLine("Книга не найдена.");
            return;
        }

        Console.Write($"Текущее название ({b.title}). Новое название (Enter чтобы оставить): ");
        var title = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(title))
            b.title = title;

        Console.Write($"Текущее количество страниц ({b.publication_year}). Новое количество страниц (Enter чтобы оставить): ");
        var pagesInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(pagesInput) && int.TryParse(pagesInput, out var newPages))
            b.publication_year = newPages;

        svc.UpdateBook(b);
    }

    static void DeleteBookInteractive(ILibraryService svc)
    {
        Console.Write("Введите id книги для удаления: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Неверный id.");
            return;
        }

        Console.Write("Подтвердить удаление? (y/N): ");
        var confirm = Console.ReadKey(true).KeyChar;
        Console.WriteLine();
        if (confirm == 'y' || confirm == 'Y')
        {
            svc.DeleteBook(id);
        }
        else
        {
            Console.WriteLine("Удаление отменено.");
        }
    }
}
