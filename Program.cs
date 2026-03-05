using FoodCampus.Application.UseCases;
using FoodCampus.Infrastructure.Repositories;
using FoodCampus.Domain.Entities;

// C# 14: Log de inicio usando nameof con sintaxis de acceso (Pure DI / No vinculado)
Console.WriteLine($"Iniciando el sistema de {nameof(FoodCampus)}...");

// Cadena de conexión real solicitada
string connectionString = "workstation id=Test_Utm_ldcc.mssql.somee.com;packet size=4096;user id=UTM_LD;pwd=12345678;data source=Test_Utm_ldcc.mssql.somee.com;persist security info=False;initial catalog=Test_Utm_ldcc;TrustServerCertificate=True";

// Pure DI: Instanciación manual de dependencias
var restauranteRepo = new RestauranteRepository(connectionString);
var pedidoRepo = new PedidoRepository(connectionString);

var registerRestauranteUseCase = new RegisterRestauranteUseCase(restauranteRepo);
var getRestaurantesUseCase = new GetRestaurantesUseCase(restauranteRepo);
var registerPedidoUseCase = new RegisterPedidoUseCase(pedidoRepo);
var getPedidosByUsuarioUseCase = new GetPedidosByUsuarioUseCase(pedidoRepo);

bool salir = false;

while (!salir)
{
    Console.WriteLine("\n========================================");
    Console.WriteLine("       FOODCAMPUS - DELIVERY           ");
    Console.WriteLine("========================================");
    Console.WriteLine("1. Registrar restaurante");
    Console.WriteLine("2. Consultar restaurantes");
    Console.WriteLine("3. Registrar pedido");
    Console.WriteLine("4. Consultar pedidos");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");

    if (!int.TryParse(Console.ReadLine(), out int opcion))
    {
        Console.WriteLine("Por favor, ingrese un número válido.");
        continue;
    }

    try
    {
        switch (opcion)
        {
            case 1:
                await MenuRegistrarRestaurante(registerRestauranteUseCase);
                break;
            case 2:
                await MenuListarRestaurantes(getRestaurantesUseCase);
                break;
            case 3:
                await MenuRegistrarPedido(registerPedidoUseCase);
                break;
            case 4:
                await MenuListarPedidos(getPedidosByUsuarioUseCase);
                break;
            case 5:
                salir = true;
                break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"ERROR: {ex.Message}");
        Console.ForegroundColor = ConsoleColor.Gray;
    }
}

async Task MenuRegistrarRestaurante(IRegisterRestauranteUseCase useCase)
{
    var restaurante = new Restaurante();
    Console.Write("Nombre: ");
    restaurante.Nombre = Console.ReadLine() ?? "";
    Console.Write("Especialidad: ");
    restaurante.Especialidad = Console.ReadLine();
    
    Console.Write("Horario Apertura (HH:mm): ");
    if (TimeOnly.TryParse(Console.ReadLine(), out var apertura)) restaurante.HorarioApertura = apertura;
    
    Console.Write("Horario Cierre (HH:mm): ");
    if (TimeOnly.TryParse(Console.ReadLine(), out var cierre)) restaurante.HorarioCierre = cierre;

    int id = await useCase.ExecuteAsync(restaurante);
    Console.WriteLine($"Restaurante registrado con éxito. ID: {id}");
}

async Task MenuListarRestaurantes(IGetRestaurantesUseCase useCase)
{
    var lista = await useCase.ExecuteAsync();
    Console.WriteLine("\n--- RESTAURANTES ---");
    foreach (var r in lista)
    {
        Console.WriteLine($"[{r.Id}] {r.Nombre} - {r.Especialidad} ({r.HorarioApertura} - {r.HorarioCierre})");
    }
}

async Task MenuRegistrarPedido(IRegisterPedidoUseCase useCase)
{
    var pedido = new Pedido { FechaHora = DateTime.Now };
    Console.Write("ID Usuario: ");
    if (int.TryParse(Console.ReadLine(), out int idU)) pedido.IdUsuario = idU;
    
    Console.Write("Costo Envío: ");
    if (decimal.TryParse(Console.ReadLine(), out decimal costo)) pedido.CostoEnvio = costo;

    var detalles = new List<DetallePedido>();
    bool masDetalles = true;
    while (masDetalles)
    {
        var d = new DetallePedido();
        Console.Write("ID Platillo: ");
        if (int.TryParse(Console.ReadLine(), out int idP)) d.IdPlatillo = idP;
        Console.Write("Cantidad: ");
        if (int.TryParse(Console.ReadLine(), out int cant)) d.Cantidad = cant;
        Console.Write("Subtotal: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal sub)) d.Subtotal = sub;
        
        detalles.Add(d);
        Console.Write("¿Agregar otro producto? (s/n): ");
        if (Console.ReadLine()?.ToLower() != "s") masDetalles = false;
    }

    int idPedido = await useCase.ExecuteAsync(pedido, detalles);
    Console.WriteLine($"Pedido registrado con éxito. ID: {idPedido}");
}

async Task MenuListarPedidos(IGetPedidosByUsuarioUseCase useCase)
{
    Console.Write("ID Usuario: ");
    if (int.TryParse(Console.ReadLine(), out int idUsuario))
    {
        var pedidos = await useCase.ExecuteAsync(idUsuario);
        Console.WriteLine($"\n--- PEDIDOS DEL USUARIO {idUsuario} ---");
        foreach (var p in pedidos)
        {
            Console.WriteLine($"ID: {p.IdPedido} | Fecha: {p.FechaHora} | Envío: {p.CostoEnvio:C}");
        }
    }
}
