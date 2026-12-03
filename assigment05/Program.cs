namespace assigment05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question01
            //Book book = new Book();

            //Console.WriteLine(book.password);
            ////we get a compilation error because password is private and cannot be accessed outside the Book class.


            #endregion
            #region question02
            //Book book = new Book();

            //Console.WriteLine(book.copiesInStock);
            //yes complite because copiesInStock is internal and can be accessed within the same assembly
            #endregion
            #region question03
            //Book book = new Book();
            //book.Title = "clean code";
            //Console.WriteLine(book.Title);

            #endregion
            #region question04
            //Book book = new Book();
            //book.Genre = Genre.Science;
            //Console.WriteLine(book.Genre);
            #endregion
            #region question05
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion
            #region question06
            //int genreNumber = 1;

            //Genre genre = (Genre)genreNumber;

            //Console.WriteLine(genre);
            #endregion
            #region question07
            //Genre genre = Genre.Fiction;

            //string genreName = genre.ToString();

            //Console.WriteLine(genreName);
            #endregion
            #region question08

            //string genreText = "Science";

            //Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);

            //Console.WriteLine(genre);
            #endregion
            #region question09
            //string genreText = "Mystery";

            //if (Enum.TryParse(genreText, out Genre genre))
            //{
            //    Console.WriteLine(genre);
            //}
            //else
            //{
            //    Console.WriteLine("Unknown genre");
            //}
            #endregion
        }
    }
}
