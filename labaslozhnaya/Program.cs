namespace labaslozhnaya
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library<Book> bookLibrary = new Library<Book>();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== БИБЛИОТЕКА =====");
                Console.WriteLine("1 - Добавить книгу");
                Console.WriteLine("2 - Показать книги");
                Console.WriteLine("3 - Выдать книгу");
                Console.WriteLine("4 - Вернуть книгу");
                Console.WriteLine("5 - Найти книгу");
                Console.WriteLine("6 - Экспорт в JSON");
                Console.WriteLine("0 - Выход");

                Console.Write("Выбор: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Введите название книги: ");
                            string title = Console.ReadLine();

                            Console.Write("Введите автора книги: ");
                            string author = Console.ReadLine();

                            Console.Write("Год издания: ");
                            int year = int.Parse(Console.ReadLine());

                            Console.Write("Страницы: ");
                            int pages = int.Parse(Console.ReadLine());

                            Console.Write("Жанр: ");
                            string genre = Console.ReadLine();

                            Book book = new Book(title, author, year, pages, genre);

                            bookLibrary.Add((book));
                            Console.WriteLine($"Книга '{title}' добавлена в библиотеку.");
                            break;



                        case "2":


                            bookLibrary.PrintAll();
                            break;


                        case "3":


                            Console.Write("Введите название книги: ");
                            string borrowTitle = Console.ReadLine();

                            bookLibrary.BorrowMedia(borrowTitle);

                            Console.WriteLine("Книга выдана.");
                            break;


                        case "4":

                            Console.Write("Введите название книги для возврата: ");
                            string returnTitle = Console.ReadLine();

                            var bookToReturn = bookLibrary.FindByTitle(returnTitle);
                            if (bookToReturn != null)
                            {
                                bookLibrary.ReturnMedia(returnTitle);
                                Console.WriteLine($"Книга '{returnTitle}' возвращена.");
                            }
                            else
                            {
                                Console.WriteLine($"Книга '{returnTitle}' не найдена.");
                            }
                            break;


                        case "5":


                            Console.Write("Введите название книги для поиска: ");
                            string searchTitle = Console.ReadLine();

                            var foundBook = bookLibrary.FindByTitle(searchTitle);

                            if (foundBook != null)
                            {
                                Console.WriteLine($"Найдена книга: {foundBook.Title} by {foundBook.Author}");
                            }
                            else
                            {
                                Console.WriteLine($"Книга '{searchTitle}' не найдена.");
                            }
                            break;


                        case "6":


                            bookLibrary.ExportToJson("books.json");

                            Console.WriteLine("Экспорт завершён.");
                            break;

                        case "0":
                            running = false;
                            Console.WriteLine("Выход из программы.");
                            break;

                        default:
                            Console.WriteLine("Неверный выбор. Пожалуйста, выберите снова.");
                            break;
                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
    }
}
