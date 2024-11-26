namespace PersonReadsBook
{
    public class Book
    {
        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }
        public string Title { get; set; }
        public string Author { get; set; }
    }
    class Person
    {
        public Person(string name)
        {
            Name = name;
        }
        public string Name { get; set; }
        public void Reading(Book book)
        {
            Console.WriteLine($"{Name} чете \"{book.Title}\".");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person("Ани Димитрова");
            Book book = new Book("Под игото", "Иван Вазов");
            person.Reading(book);
        }
    }
}