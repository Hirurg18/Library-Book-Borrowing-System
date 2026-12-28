using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;
using static Library_Book_Borrowing_System.Tests.LibraryTestHelpers;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class ErrorProperties
    {
        // Виняток · некоректна кількість копій
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public Property Creating_book_without_copies_throws(string isbn, int copies)
        {
            bool applicable = copies < 1;
            bool ok = true;
            if (applicable)
            {
                Action act = () => new Book(isbn, "Кобзар", copies);
                act.Should().Throw<ArgumentException>();
            }
            return ok.When(applicable);
        }

        // Виняток · видача, коли копій немає
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Borrow_without_available_copies_throws(Book source)
        {
            var book = source.Copy();
            for (var i = 0; i < source.TotalCopies; i++)
            {
                book.Borrow();
            }

            Action act = () => book.Borrow();

            act.Should().Throw<InvalidOperationException>();
        }

        // Виняток · повернення, коли всі копії на місці
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Return_when_all_copies_are_in_library_throws(Book source)
        {
            var book = source.Copy();

            Action act = () => book.Return();

            act.Should().Throw<InvalidOperationException>();
        }

        // Виняток · повернення книги, якої користувач не брав; стан не змінюється
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Returning_book_of_another_user_throws(Book source, User first, User second)
        {
            var book = source.Copy();
            var owner = new User(first.Name);
            var stranger = new User(second.Name);
            var service = CreateService(book, owner, stranger);
            service.BorrowBook(owner.Id, book.Isbn);
            var before = book.AvailableCopies;

            Action act = () => service.ReturnBook(stranger.Id, book.Isbn);

            act.Should().Throw<InvalidOperationException>();
            book.AvailableCopies.Should().Be(before);
            owner.BorrowedIsbns.Should().Contain(book.Isbn);
        }
    }
}
