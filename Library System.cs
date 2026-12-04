
//Khaled Osama Abdalaziz
// Grade 3
// task 2
using System;
namespace LibrarySystem
{
    abstract class LibraryItem
    {
        public string Title { get; set; }
        public int PublishYear { get; set; }
        public LibraryItem(string title, int publishYear)
        {
            Title = title;
            PublishYear = publishYear;
        }
        public void ShowBasicInfo()
        {
            Console.WriteLine($"Title: {Title}, Year: {PublishYear}");
        }
        public abstract void DisplayDetails();
    }
    class Book : LibraryItem
    {
        public string Author { get; set; }
        public Book(string title, int publishYear, string author)
            : base(title, publishYear)
        {
            Author = author;
        }
        public override void DisplayDetails()
        {
            ShowBasicInfo();
            Console.WriteLine($"Author: {Author}");
        }
    }
    class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public Magazine(string title, int publishYear, int issueNumber)
            : base(title, publishYear)
        {
            IssueNumber = issueNumber;
        }
        public override void DisplayDetails()
        {
            ShowBasicInfo();
            Console.WriteLine($"Issue Number: {IssueNumber}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            LibraryItem item1 = new Book("C# in Depth", 2019, "John Skeet");

            LibraryItem item2 = new Magazine("Science Weekly", 2024, 12);

            item1.DisplayDetails();

            Console.WriteLine();

            item2.DisplayDetails();
        }
    }
}

