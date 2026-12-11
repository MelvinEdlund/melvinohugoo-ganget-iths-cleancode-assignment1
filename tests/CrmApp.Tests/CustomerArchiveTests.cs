
using CrmApp;

namespace CrmApp.Tests;

public class CustomerArchiveTests
{
    [Fact]
    public void Regular_customer_can_be_archived()
    {
        var customer = new Customer();

        Assert.True(customer.CanArchive);
    }

    [Fact]
    public void Premium_customer_cannot_be_archived()
    {
        var customer = new PremiumCustomer();

        Assert.False(customer.CanArchive);
    }

    [Fact]
    public void Archiving_premium_customer_does_not_throw()
    {
        var customer = new PremiumCustomer();

        var exception = Record.Exception(() => customer.Archive());

        Assert.Null(exception);
    }
}
