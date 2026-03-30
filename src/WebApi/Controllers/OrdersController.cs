using System;

namespace WebApi.Controllers
{

    // Controlador de ordenes (actualmente sin uso - los endpoints estan en Program.cs).
    // Corregido: Clase estatica con metodo estatico y uso de constante (S1118).

    public static class OrdersController
    {

        // Mensaje informativo sobre el estado del controlador.
        // Corregido:: Metodo estatico y uso de constante.

        private const string InfoMessage = "This controller does nothing. Endpoints are in Program.cs";

        public static string GetInfo() => InfoMessage;
    }
}
