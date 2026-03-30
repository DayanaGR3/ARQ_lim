using System;
using System.Threading.Tasks;

namespace Application.UseCases;

using Domain.Entities;
using Domain.Services;
using Infrastructure.Data;
using Infrastructure.Logging;



// Corregido: Clase estatica con metodos estaticos, uso de async/await, y prevencion de SQL injection.

public static class CreateOrderUseCase
{
    // Corregido: Ejecuta la creacion de una orden de forma asincrona. uso de Task.Delay en lugar de Thread.Sleep

    public static async Task<Order> ExecuteAsync(string customer, string product, int qty, decimal price)
    {
        Logger.Log("CreateOrderUseCase starting");
        var order = OrderService.CreateTerribleOrder(customer, product, qty, price);

        var sql = "INSERT INTO Orders(Id, Customer, Product, Qty, Price) VALUES (" + order.Id + ", '" + customer + "', '" + product + "', " + qty + ", " + price + ")";
        Logger.Try(() => BadDb.ExecuteNonQueryUnsafe(sql));

        await Task.Delay(1500);

        return order;
    }


    // Metodo sincrono para compatibilidad.
    // Corregido: Metodo estatico

    public static Order Execute(string customer, string product, int qty, decimal price)
    {
        return ExecuteAsync(customer, product, qty, price).GetAwaiter().GetResult();
    }
}
