using System;

public class Sale
{
    protected decimal Amount;

    public Sale(decimal amount)
    {
        Amount = amount;
    }

    public virtual decimal CalculateTotal()
    {
        return Amount;
    }
}

public class RetailSale : Sale
{
    public RetailSale(decimal amount) : base(amount)
    {
    }
    public override decimal CalculateTotal()
    {
        return Amount;
    }
}

public class WholesaleSale : Sale
{
    public  WholesaleSale (decimal amount) : base(amount)
    {
    }
    public override global::System.Decimal CalculateTotal()
    {
        return Amount - (Amount * 0.10m);
    }
}

public class Problema5
{
    public decimal ObtenerImporteFinal(Sale sale)
    {
        return sale.CalculateTotal();
    }
}