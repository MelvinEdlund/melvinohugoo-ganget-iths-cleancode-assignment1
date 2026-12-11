namespace CrmApp.Tests;

public class CrmServiceRepositoryTests
{
    [Fact]
    public void GetAll_returns_customers_from_the_repository()
    {
        var customers = new List<Customer> { new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" } };
        var repo = new InMemoryCrmRepository(customers, new List<Note>());
        var svc = new CrmService(repo);

        var result = svc.GetAll();

        Assert.Equal("Anna", Assert.Single(result).Name);
    }

    [Fact]
    public void Add_puts_customer_in_the_repository()
    {
        var repo = new InMemoryCrmRepository(new List<Customer>(), new List<Note>());
        var svc = new CrmService(repo);

        svc.Add(new Customer { Name = "Bo", Email = "bo@example.test" });

        Assert.Equal("Bo", Assert.Single(repo.Customers).Name);
    }
}
