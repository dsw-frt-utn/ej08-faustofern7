using System;

public class Problema2
{
    public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
    {
        decimal total;
        if (quantity <= 0)
        {
            total = 0;
        }
        else
        {
            total = quantity * unitPrice;
        }
        var resumenVenta = new
        {
            Code = productCode,
            Description = productDescription,
            Quantity = quantity,
            Total = total,
        };
        return $"{resumenVenta.Code}-{resumenVenta.Description}-{resumenVenta.Total}";
    }
}
