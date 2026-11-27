namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            // Book b1 = new Book();
            //Console.WriteLine(b1.Password); // cant access because its private so it will give error you can access it inside the class only
            #endregion

            #region question 2
            // Book b1 = new Book();
            //Console.WriteLine(b1.copiesInStock);//it will print because internal give access to all in same project 
            #endregion

            #region Q 3
            //Book b1 = new Book();
            //b1.Title = "C#";
            //Console.WriteLine(b1.Title);
            #endregion

            #region Q 4
            //Book b1 = new Book();
            //b1.BookGenre = Genre.Science;
            //Console.WriteLine(b1.BookGenre);

            #endregion

            #region Q 5
            //Book b1 = new Book();
            //b1.BookGenre = Genre.Science;
            //Console.WriteLine((int)b1.BookGenre);
            #endregion

            #region Q 6
            //int genreNumber = 1;
            //Genre genre = (Genre)genreNumber;
            //Console.WriteLine(genre);
            #endregion

            #region Q 7
            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());
            #endregion

            //#region Q 8
            //string genreText = "Science";
            //Genre genre = Enum.Parse<Genre>(genreText);
            //Console.WriteLine(genre);
            //#endregion

            #region Q 9
            string genreText = "Mystery";
            bool isParsed = Enum.TryParse<Genre>(genreText, out Genre parsedGenre);
            if (isParsed)
            {
                Console.WriteLine(parsedGenre);
            }
            else
            {
                Console.WriteLine("Unknown Genre");
            }
            #endregion

        }
    }
}
