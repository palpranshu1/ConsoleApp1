public class BulkOrder : Order
{
    public override decimal ApplyPricingRules(decimal total)
    {
        if (total > 1000)
            return total * 0.9m;

        return total;
    }
}



