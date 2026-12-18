namespace CrmApp;

public interface IPricingRule
{
    string CustomerType { get; }
    double Calculate(double price);
}

public class StandardPricingRule : IPricingRule
{
    public string CustomerType => "Standard";

    public double Calculate(double price)
    {
        return price * (1 + PricingCalculator.VatRate);
    }
}

public class PremiumPricingRule : IPricingRule
{
    private const double DiscountRate = 0.1;

    public string CustomerType => "Premium";

    public double Calculate(double price)
    {
        return (price - price * DiscountRate) * (1 + PricingCalculator.VatRate);
    }
}

public class VipPricingRule : IPricingRule
{
    private const double DiscountRate = 0.2;

    public string CustomerType => "VIP";

    public double Calculate(double price)
    {
        return price * (1 + PricingCalculator.VatRate) * (1 - DiscountRate);
    }
}

public class StudentPricingRule : IPricingRule
{
    private const double DiscountRate = 0.15;

    public string CustomerType => "Student";

    public double Calculate(double price)
    {
        return (price - price * DiscountRate) * (1 + PricingCalculator.VatRate);
    }
}

public class PricingCalculator
{
    public const double VatRate = 0.25;

    private readonly IReadOnlyDictionary<string, IPricingRule> _rules;

    public PricingCalculator(IEnumerable<IPricingRule> rules)
    {
        _rules = rules.ToDictionary(rule => rule.CustomerType, StringComparer.Ordinal);
    }

    public IEnumerable<string> CustomerTypes => _rules.Keys;

    public double Calculate(Customer customer, double price)
    {
        if (_rules.TryGetValue(customer.Type, out var rule))
        {
            return rule.Calculate(price);
        }

        if (_rules.TryGetValue("Standard", out var standardRule))
        {
            return standardRule.Calculate(price);
        }

        throw new InvalidOperationException("A Standard pricing rule must be registered as the fallback.");
    }
}
