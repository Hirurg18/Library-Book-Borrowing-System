using FluentAssertions;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;
using static Library_Book_Borrowing_System.Tests.LibraryTestHelpers;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class InvariantProperties
    {
        // P2 · Інваріант
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Available_copies_stay_between_zero_and_total(Book source, bool[] actions)
        {
            var book = source.Copy();

            foreach (var isBorrow in actions)
            {
                TryDo(isBorrow ? book.Borrow : book.Return);

                book.AvailableCopies.Should().BeInRange(0, book.TotalCopies);
            }
        }

        // P7 · Легко перевірити
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Issued_copies_match_user_lists(Book source, User[] readers)
        {
            var book = source.Copy();
            var users = readers.Select(reader => new User(reader.Name)).ToArray();
            var service = CreateService(book, users);

            foreach (var user in users)
            {
                TryDo(() => service.BorrowBook(user.Id, book.Isbn));
            }

            var onHands = users.Sum(user => user.BorrowedIsbns.Count);
            (onHands + book.AvailableCopies).Should().Be(book.TotalCopies);
        }
    }
}
