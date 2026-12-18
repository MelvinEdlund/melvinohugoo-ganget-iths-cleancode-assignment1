namespace CrmApp.Tests;

public class CustomerValidatorTests
{
    [Fact]
    public void Empty_name_gives_namn_saknas()
    {
        Assert.Equal("Namn saknas", CustomerValidator.Validate("", "anna@example.test"));
    }

    [Fact]
    public void Empty_email_gives_epost_saknas()
    {
        Assert.Equal("E-post saknas", CustomerValidator.Validate("Anna", ""));
    }

    [Fact]
    public void Email_without_at_gives_ogiltig_epost()
    {
        Assert.Equal("Ogiltig e-post", CustomerValidator.Validate("Anna", "anna.example.test"));
    }

    [Fact]
    public void Email_without_domain_gives_ogiltig_epost()
    {
        Assert.Equal("Ogiltig e-post", CustomerValidator.Validate("Anna", "anna@"));
    }

    [Fact]
    public void Valid_customer_gives_no_error()
    {
        Assert.Equal("", CustomerValidator.Validate("Anna", "anna@example.test"));
    }
}
