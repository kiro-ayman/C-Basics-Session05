namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            Book b1 = new Book();
           Console.WriteLine(b1.Password); // cant access because its private so it will give error you can access it inside the class only
            #endregion

        }
    }
}
