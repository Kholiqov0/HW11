using System;

interface Readable
{
    void Read();
}

interface Borrowable
{
    void Borrow();
    void ReturnBook();
}

abstract class AbstractBook : Readable
{
    private string? title;
    private string? author;

    public string GetTitle()
    {
        return title;
    }

    public void SetTitle(string title)
    {
        this.title = title;
    }

    public string GetAuthor()
    {
        return author;
    }

    public void SetAuthor(string author)
    {
        this.author = author;
    }

    public void Read()
    {
        Console.WriteLine($"Book '{title}' (Athor: {author}) is reading.");
    }
}

class Book : AbstractBook, Borrowable
{
    public void Borrow()
    {
        Console.WriteLine($"Book '{GetTitle()}' borrow for reading.");
    }

    public void ReturnBook()
    {
        Console.WriteLine($"Book '{GetTitle()}' get .");
    }
}

