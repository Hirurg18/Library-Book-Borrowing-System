using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class BookProperties
    {
        // P1 · Туди й назад
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public Property Borrow_then_return_restores_available_copies(Book source, bool[] history)
        {
            var book = source.CopyWithHistory(history);
            var before = book.AvailableCopies;
            bool applicable = before > 0;
            bool ok = true;
            if (applicable)
            {
                book.Borrow();
                book.Return();
                ok = book.AvailableCopies == before;
            }
            return ok.When(applicable);
        }

        // P8 · Без винятків
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Borrowing_every_copy_does_not_throw(Book source)
        {
            var book = source.Copy();

            Action act = () =>
            {
                for (var i = 0; i < source.TotalCopies; i++)
                {
                    book.Borrow();
                }
            };

            act.Should().NotThrow();
        }

        // P6 · Метаморфічна
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Extra_copies_increase_availability_by_same_amount(Book source, PositiveInt extra)
        {
            var small = source.Copy();
            var large = new Book(source.Isbn, source.Title, source.TotalCopies + extra.Get);

            for (var i = 0; i < source.TotalCopies; i++)
            {
                small.Borrow();
                large.Borrow();
            }

            (large.AvailableCopies - small.AvailableCopies).Should().Be(extra.Get);
        }
    }
}
