

// 1) Abstraction: Define a common template (what needs to be done)
abstract class LibraryItem
{
    public int Id { get; protected set; }
    public string Title { get; protected set; }

    protected LibraryItem(int id, string title)
    {
        Id = id;
        Title = title;
    }

    public abstract void DisplayInfo();
}

// 2) Interface for loan functionality (a "contract")
interface ILoanable
{
    bool IsBorrowed { get; }
    void Borrow();
    void Return();
}

// 3) Concrete type: Book
class Book : LibraryItem, ILoanable
{
    public string Author { get; private set; }
    public bool IsBorrowed { get; private set; }

    public Book(int id, string title, string author) : base(id, title)
    {
        Author = author;
        IsBorrowed = false;
    }

    public override void DisplayInfo()
    {
        string status = IsBorrowed ? "Borrowed" : "Available";
        Console.WriteLine($"[{Id}] {Title} - {Author} ({status})");
    }

    public void Borrow()
    {
        if (IsBorrowed) throw new InvalidOperationException("Already borrowed.");
        IsBorrowed = true;
    }

    public void Return()
    {
        if (!IsBorrowed) throw new InvalidOperationException("This book is not borrowed.");
        IsBorrowed = false;
    }
}

// 4) Simple library manager
class Library
{
    private readonly List<Book> _books = new();
    private int _nextId = 1;

    public IReadOnlyList<Book> Books => _books.AsReadOnly();

    public Book AddBook(string title, string author)
    {
        var book = new Book(_nextId++, title, author);
        _books.Add(book);
        return book;
    }

    public Book? FindBook(int id) => _books.Find(b => b.Id == id);

    public void ListAll()
    {
        if (_books.Count == 0)
        {
            Console.WriteLine("No books yet.");
            return;
        }
        foreach (var b in _books)
            b.DisplayInfo();
    }
}

class Problem4
{
    public static void Main(string[] args)
    {
        var library = new Library();

        library.AddBook("Clean Code", "Robert C. Martin");
        library.AddBook("The Pragmatic Programmer", "Andrew Hunt, David Thomas");
        library.AddBook("Introduction to Algorithms", "Cormen et al.");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Simple Book Manager (Abstraction Demo) ===");
            Console.WriteLine("1) List books");
            Console.WriteLine("2) Add book");
            Console.WriteLine("3) Borrow book");
            Console.WriteLine("4) Return book");
            Console.WriteLine("5) Exit");
            Console.Write("Select: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    library.ListAll();
                    break;

                case "2":
                    Console.Write("Title: ");
                    var title = ReadNonEmpty();

                    Console.Write("Author: ");
                    var author = ReadNonEmpty();

                    var added = library.AddBook(title, author);
                    Console.WriteLine($"Added: [{added.Id}] {added.Title} - {added.Author}");
                    break;

                case "3":
                    Console.Write("Enter book id to borrow: ");
                    if (!TryReadInt(out var borrowId))
                        break;

                    var b = library.FindBook(borrowId);
                    if (b is null)
                    {
                        Console.WriteLine("Book not found.");
                        break;
                    }
                    try
                    {
                        b.Borrow();
                        Console.WriteLine("Borrowed.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case "4":
                    Console.Write("Enter book id to return: ");
                    if (!TryReadInt(out var returnId))
                        break;

                    var r = library.FindBook(returnId);
                    if (r is null)
                    {
                        Console.WriteLine("Book not found.");
                        break;
                    }
                    try
                    {
                        r.Return();
                        Console.WriteLine("Returned.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case "5":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid menu.");
                    break;
            }
        }

        static string ReadNonEmpty()
        {
            while (true)
            {
                var s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.Write("Please enter a non-empty value: ");
            }
        }

        static bool TryReadInt(out int value)
        {
            var s = Console.ReadLine();
            if (int.TryParse(s, out value)) return true;
            Console.WriteLine("Please enter a valid integer id.");
            return false;
        }
    }
}
