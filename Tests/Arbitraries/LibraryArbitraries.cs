using FsCheck;
using FsCheck.Fluent;
using Library_Book_Borrowing_System.Domain;

namespace Library_Book_Borrowing_System.Tests.Arbitraries
{
    /// <summary>
    /// Генератори валідних даних для тестів бібліотеки.
    /// </summary>
    public static class LibraryArbitraries
    {
        /// <summary>ISBN: рядок із 10 або 13 цифр.</summary>
        public static Arbitrary<string> Isbn()
            => Gen.OneOf(Digits(10), Digits(13)).ToArbitrary();

        /// <summary>
        /// Книга: ISBN береться з Isbn(), кількість копій від 1 до 20.
        /// Граничний випадок «одна копія» трапляється приблизно в половині книг.
        /// </summary>
        public static Arbitrary<Book> Book()
        {
            var copies = Gen.OneOf(Gen.Constant(1), Gen.Choose(1, 20));

            var books =
                from isbn in Isbn().Generator
                from title in Title()
                from count in copies
                select new Book(isbn, title, count);

            return books.ToArbitrary();
        }

        /// <summary>Користувач: Id створюється автоматично, генерується лише ім'я.</summary>
        public static Arbitrary<User> User()
            => Gen.Elements("Олена", "Андрій", "Марія", "Тарас", "Ірина")
                .Select(name => new User(name))
                .ToArbitrary();

        private static Gen<string> Title()
            => Gen.Elements("Кобзар", "Тигролови", "Місто", "Захар Беркут", "Лісова пісня");

        private static Gen<string> Digits(int length)
            => Gen.Choose(0, 9).ArrayOf(length).Select(digits => string.Concat(digits));
    }
}
