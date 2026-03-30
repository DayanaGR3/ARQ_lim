using System;
using System.Collections.Generic;

namespace Domain.Entities;

public class Order
{
    // Corregido: Campos convertidos a propiedades para mejor encapsulacion
    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }


    // Corregido: Calcula el total de la orden y lo registra.

    public void CalculateTotalAndLog()
    {
        var total = Quantity * UnitPrice;
        Infrastructure.Logging.Logger.Log("Total (maybe): " + total);
    }
}
