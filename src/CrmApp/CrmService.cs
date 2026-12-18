
namespace CrmApp;

public interface INoteService
{
    List<Note> GetNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
}

public interface ICrmService
{
    List<Customer> GetAll();
    Customer? GetById(int id);
    void Add(Customer c);
    void Update(Customer c);
    void Delete(int id);
    void Archive(int id);
    List<Customer> Search(string q);
    double GetTotalValue();
    void SendWelcomeMail(Customer c);
    string Stats();
    string ExportCsv();
}

public class CrmService : ICrmService, INoteService
{
    private readonly ICrmRepository _repo;

    public CrmService(ICrmRepository repo)
    {
        _repo = repo;
    }

    public List<Customer> GetAll() => _repo.Customers;

    public Customer? GetById(int id) =>
        _repo.Customers.FirstOrDefault(c => c.Id == id);

    public void Add(Customer c)
    {
        if (_repo.Customers.Any(x => x.Email == c.Email))
            throw new InvalidOperationException("E-post finns redan");

        c.Id = _repo.Customers.Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
        _repo.Customers.Add(c);
    }

    public void Update(Customer c)
    {
        var old = GetById(c.Id);
        if (old == null) return;

        if (!Helpers.IsValidEmail(c.Email))
            throw new InvalidOperationException("Ogiltig e-post");

        if (c.Name == "")
            throw new InvalidOperationException("Namn saknas");

        old.Name = c.Name;
        old.Email = c.Email;
        old.Company = c.Company;
        old.DealValue = c.DealValue;
    }

    public void Delete(int id)
    {
        _repo.Customers.RemoveAll(c => c.Id == id);
    }

    public void Archive(int id)
    {
        GetById(id)?.Archive();
    }

    public List<Customer> Search(string q)
    {
        return _repo.Customers
            .Where(c =>
                c.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                c.Company.Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // NoteService functionality

    public List<Note> GetNotes() => _repo.Notes;

    public void AddNote(Note n)
    {
        n.Id = _repo.Notes.Count + 1;
        _repo.Notes.Add(n);
    }

    public void DeleteNote(int id)
    {
        _repo.Notes.RemoveAll(n => n.Id == id);
    }

    public double GetTotalValue() =>
        _repo.Customers.Sum(c => c.DealValue);

    public void SendWelcomeMail(Customer c)
    {
        Console.WriteLine("Skickar mejl till " + c.Email + ": Välkommen " + c.Name);
    }

    public string Stats()
    {
        int a = 0, b = 0, d = 0;
        double sa = 0, sb = 0, sd = 0;

        foreach (var x in _repo.Customers)
        {
            if (x.Status == "Active") { a++; sa += x.DealValue; }
            else if (x.Status == "Lead") { b++; sb += x.DealValue; }
            else if (x.Status == "Lost") { d++; sd += x.DealValue; }
        }

        string r = "";

        if (a > 0) r += "Active: " + a + " st, snitt " + sa / a + "\n";
        if (b > 0) r += "Lead: " + b + " st, snitt " + sb / b + "\n";
        if (d > 0) r += "Lost: " + d + " st, snitt " + sd / d + "\n";

        Console.WriteLine(r);
        return r;
    }

    public string ExportCsv()
    {
        var s = "id;namn;epost\n";

        foreach (var c in _repo.Customers)
            s += c.Id + ";" + c.Name + ";" + c.Email + "\n";

        return s;
    }
}
