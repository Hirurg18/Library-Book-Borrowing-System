using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;
using static Library_Book_Borrowing_System.Tests.LibraryTestHelpers;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class UserProperties
    {
        // P1 · Туди й назад
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Borrow_then_return_restores_user_list(Book source, User reader, string[] otherIsbns)
        {
            var book = source.Copy();
            var user = new User(reader.Name);
            user.BorrowedIsbns.AddRange(otherIsbns);
            var service = CreateService(book, user);

            service.BorrowBook(user.Id, book.Isbn);
            user.BorrowedIsbns.Should().Contain(book.Isbn);

            service.ReturnBook(user.Id, book.Isbn);
            user.BorrowedIsbns.Should().Equal(otherIsbns);
        }

        // P4 · Різні шляхи
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public Property Order_of_readers_does_not_matter(Book source, User first, User second)
        {
            bool applicable = source.TotalCopies >= 2;
            bool ok = true;
            if (applicable)
            {
                var direct = BorrowInOrder(source.Copy(), first.Name, second.Name);
                var reversed = BorrowInOrder(source.Copy(), second.Name, first.Name);

                ok = direct.Available == reversed.Available
                    && direct.EarlierList.SequenceEqual(reversed.LaterList)
                    && direct.LaterList.SequenceEqual(reversed.EarlierList);
            }
            return ok.When(applicable);
        }

        // P5 · Оракул
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public Property Service_borrow_matches_direct_borrow(Book source, User reader, bool[] history)
        {
            var viaService = source.CopyWithHistory(history);
            var direct = source.CopyWithHistory(history);
            bool applicable = direct.AvailableCopies > 0;
            bool ok = true;
            if (applicable)
            {
                var user = new User(reader.Name);
                CreateService(viaService, user).BorrowBook(user.Id, viaService.Isbn);
                direct.Borrow();
                ok = viaService.AvailableCopies == direct.AvailableCopies;
            }
            return ok.When(applicable);
        }

        /// <summary>Двоє читачів беруть книгу один за одним; повертається кінцевий стан.</summary>
        private static (int Available, List<string> EarlierList, List<string> LaterList) BorrowInOrder(
            Book book, string earlierName, string laterName)
        {
            var earlier = new User(earlierName);
            var later = new User(laterName);
            var service = CreateService(book, earlier, later);

            service.BorrowBook(earlier.Id, book.Isbn);
            service.BorrowBook(later.Id, book.Isbn);

            return (book.AvailableCopies, earlier.BorrowedIsbns, later.BorrowedIsbns);
        }
    }
}
