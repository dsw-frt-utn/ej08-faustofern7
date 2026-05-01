using System;
using Dsw2026Ej8.Problema1;

public class Problema3
{
    public string CompararCopias(int originalValue, Product product)
    {
        int copiaOriginalValue = originalValue;
        copiaOriginalValue++;
        Product copiaProduct = product;
        copiaProduct.SetDescription("Producto copiado");

        return $"{originalValue}-{copiaOriginalValue}-{product.GetDescription()}";
    }
}