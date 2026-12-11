namespace CrmApp.Tests;

public class CharacterizationTests
{
    private readonly CrmService _svc;

    public CharacterizationTests()
    {
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna", Email = "anna@example.test", Status = "Active", DealValue = 100 },
            new Customer { Id = 2, Name = "Bo", Email = "bo@example.test", Status = "Active", DealValue = 200 },
        };
        _svc = new CrmService(new InMemoryCrmRepository(customers, new List<Note>()));
    }

    [Fact]
    public void Stats_shows_count_and_average()
    {
        Assert.Equal("Active: 2 st, snitt 150\n", _svc.Stats());
    }

    [Fact]
    public void Add_with_same_email_throws()
    {
        var customer = new Customer { Name = "Ny", Email = "anna@example.test" };

        Assert.Throws<InvalidOperationException>(() => _svc.Add(customer));
    }

    [Fact]
    public void Delete_removes_customer()
    {
        _svc.Delete(2);

        Assert.Null(_svc.GetById(2));
    }

    [Fact]
    public void Archive_sets_status_to_arkiverad()
    {
        _svc.Archive(1);

        Assert.Equal("Arkiverad", _svc.GetById(1)!.Status);
    }
}
