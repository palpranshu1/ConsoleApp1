public class ExpressOrder : Order
{
    public override decimal ApplyPricingRules(decimal total)
    {
        return total + 50;
    }
}