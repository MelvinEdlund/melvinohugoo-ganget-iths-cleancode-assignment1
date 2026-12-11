namespace CrmApp.Tests;

public class InMemoryCrmRepositoryTests
{
    [Fact]
    public void Customers_are_the_list_it_was_given()
    {
        var customers = new List<Customer> { new Customer { Id = 1, Name = "Anna" } };

        var repo = new InMemoryCrmRepository(customers, new List<Note>());

        Assert.Same(customers, repo.Customers);
    }

    [Fact]
    public void Notes_are_the_list_it_was_given()
    {
        var notes = new List<Note> { new Note { Id = 1, Text = "Ring om offerten" } };

        var repo = new InMemoryCrmRepository(new List<Customer>(), notes);

        Assert.Same(notes, repo.Notes);
    }

    [Fact]
    public void Two_repositories_do_not_share_data()
    {
        var first = new InMemoryCrmRepository(new List<Customer>(), new List<Note>());
        var second = new InMemoryCrmRepository(new List<Customer>(), new List<Note>());

        first.Customers.Add(new Customer { Id = 1, Name = "Anna" });

        Assert.Empty(second.Customers);
    }
}
