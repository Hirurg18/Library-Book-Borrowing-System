using Library_Book_Borrowing_System.Domain;

namespace Library_Book_Borrowing_System.Tests
{
    /// <summary>
    /// Допоміжні методи: незалежні копії об'єктів і підготовка їхнього стану.
    /// </summary>
    public static class LibraryTestHelpers
    {
        /// <summary>Створює незалежну копію щойно згенерованої книги (усі копії доступні).</summary>
        public static Book Copy(this Book book)
            => new(book.Isbn, book.Title, book.TotalCopies);

        /// <summary>
        /// Створює копію книги та відтворює на ній історію: true – видача, false – повернення.
        /// Недопустимі кроки до історії не потрапляють, тому стан завжди коректний.
        /// </summary>
        public static Book CopyWithHistory(this Book source, bool[] history)
        {
            var book = source.Copy();

            foreach (var isBorrow in history)
            {
                if (isBorrow && book.AvailableCopies > 0)
                {
                    book.Borrow();
                }
                else if (!isBorrow && book.AvailableCopies < book.TotalCopies)
                {
                    book.Return();
                }
            }

            return book;
        }

        /// <summary>Створює сервіс зі сховищем, у якому є вказані книга та користувачі.</summary>
        public static LibraryService CreateService(Book book, params User[] users)
        {
            var repository = new InMemoryLibraryRepository();
            repository.AddBook(book);

            foreach (var user in users)
            {
                repository.AddUser(user);
            }

            return new LibraryService(repository);
        }

        /// <summary>Виконує дію, яку домен має право відхилити.</summary>
        public static void TryDo(Action action)
        {
            try
            {
                action();
            }
            catch (InvalidOperationException)
            {
                // Відмова домену – допустимий результат: далі перевіряється стан об'єкта
            }
        }
    }
}
