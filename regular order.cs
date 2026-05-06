public class RegularOrder : Order
{
    public override decimal ApplyPricingRules(decimal total)
    {
        return total;
    }
}
