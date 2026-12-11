namespace CrmApp;

public interface ICrmRepository
{
    List<Customer> Customers { get; }
    List<Note> Notes { get; }
}

public class InMemoryCrmRepository : ICrmRepository
{
    public List<Customer> Customers { get; }
    public List<Note> Notes { get; }

    public InMemoryCrmRepository(List<Customer> customers, List<Note> notes)
    {
        Customers = customers;
        Notes = notes;
    }
}
