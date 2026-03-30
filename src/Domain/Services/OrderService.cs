using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Cryptography;

namespace Domain.Services;

using Domain.Entities;


// Corregido: Uso de colección inmutable.


public static class OrderService
{

    // Corregido: Campo privado readonly para prevenir modificacion externa

    private static readonly List<Order> _lastOrders = new List<Order>();


    // Obtiene una colección de solo lectura de las ultimas ordenes.
    // Corregido: Retorna coleccion inmutable para prevenir modificaciones externas.

    public static ReadOnlyCollection<Order> LastOrders => _lastOrders.AsReadOnly();


    // Corregido: Crea una nueva orden con un ID generado de forma segura.

    public static Order CreateTerribleOrder(string customer, string product, int qty, decimal price)
    {
        // Corregido: Uso de generador criptografico para IDs unicos y seguros
        int orderId = GenerateSecureRandomId();

        var o = new Order
        {
            Id = orderId,
            CustomerName = customer,
            ProductName = product,
            Quantity = qty,
            UnitPrice = price
        };

        _lastOrders.Add(o);
        Infrastructure.Logging.Logger.Log("Created order " + o.Id + " for " + customer);
        return o;
    }


    // Genera un ID aleatorio de forma segura.

    private static int GenerateSecureRandomId()
    {
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[4];
        rng.GetBytes(bytes);
        return Math.Abs(BitConverter.ToInt32(bytes, 0) % 9999999) + 1;
    }
}
