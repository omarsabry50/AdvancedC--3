namespace DelegateAssignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
            {
                new Book("1", "C#", new string[] { "Omar", "Ahmed" }, new DateTime(2025, 5, 1), 300),
                new Book("2", "C++", new string[] { "Mohamed", "Ali" }, new DateTime(2025, 6, 1), 400),
                new Book("3", "JS", new string[] { "Samy", "Khalid" }, new DateTime(2025, 7, 1), 500),

            };
            #region a. User Defined Delegate Datatype



            //LibraryEngine.ProcessBooks(books, new LibraryEngine.BookDelegate(BookFunctions.GetTitle));
            //LibraryEngine.ProcessBooks(books, new LibraryEngine.BookDelegate(BookFunctions.GetAuthors));
            //LibraryEngine.ProcessBooks(books, new LibraryEngine.BookDelegate(BookFunctions.GetPrice));
            #endregion

            #region b. BCL Delegates

            //Func<Book, string> fptr = BookFunctions.GetTitle;

            //foreach (var book in books)
            //{
            //    Console.WriteLine(fptr(book));
            //} 
            #endregion

            #region c. Anonymous Method (GetISBN)

            //LibraryEngine.ProcessBooks(books, delegate (Book B) { return B.ISBN; });
            #endregion

            #region d. Lambda Expression (GetPublicationDate)


            //LibraryEngine.ProcessBooks(books, (Book B) => B.PublicationDate.ToShortDateString());
            #endregion


        }
    }
}
