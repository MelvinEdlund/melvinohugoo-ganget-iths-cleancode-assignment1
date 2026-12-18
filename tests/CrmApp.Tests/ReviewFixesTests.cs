namespace CrmApp.Tests;

public class ReviewFixesTests
{
    [Fact]
    public void Update_with_email_without_domain_throws()
    {
        var customers = new List<Customer> { new Customer { Id = 1, Name = "Anna", Email = "anna@example.test" } };
        var svc = new CrmService(new InMemoryCrmRepository(customers, new List<Note>()));

        Assert.Throws<InvalidOperationException>(() => svc.Update(new Customer { Id = 1, Name = "Anna", Email = "anna@" }));
    }

    [Fact]
    public void Calculator_lists_every_registered_customer_type()
    {
        var calc = new PricingCalculator(new List<IPricingRule> { new StandardPricingRule(), new StudentPricingRule() });

        Assert.Equal(2, calc.CustomerTypes.Count());
        Assert.Contains("Student", calc.CustomerTypes);
    }
}
