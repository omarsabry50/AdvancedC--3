using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateAssignment1
{
    internal class LibraryEngine
    {
        public delegate string BookDelegate(Book B);
        public static void ProcessBooks(List<Book> bList, BookDelegate fptr)
        {
            foreach (var book in bList)
            {

                Console.WriteLine(fptr(book));
            }

        }
    }
}
