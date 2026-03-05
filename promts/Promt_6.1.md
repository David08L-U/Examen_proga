<role>
Actúa como un Backend Developer Senior experto en Dapper, SQL Server y Clean Architecture en .NET 10.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Fase: Capa de Infraestructura (Infrastructure) y Capa de Aplicación/Dominio.
6. Interfaces de Repositorios y sus implementaciones.
Ya tenemos nuestras Entidades, Modelos de Dapper y Mappers. Ahora necesitamos el código que abre la conexión hacia Somee.com y ejecuta los queries SQL.
</context>

<task>
Genera las interfaces de los repositorios ('IRestauranteRepository', 'IPedidoRepository') y sus implementaciones concretas ('RestauranteRepository', 'PedidoRepository').
</task>

<technical_requirements>
  <rule_set name="Reglas de Arquitectura Limpia">
    - Las Interfaces deben devolver y recibir Entidades de Dominio puras (ej. devolver 'IEnumerable<Restaurante>').
    - Las Implementaciones deben utilizar los Mappers creados en el paso anterior para transformar entre Entidades y Modelos de Dapper internamente.
  </rule_set>

  <rule_set name="Conexión y Dapper (Infraestructura)">
    - Utiliza 'Microsoft.Data.SqlClient' para la conexión a la base de datos ('SqlConnection').
    - Inyecta la cadena de conexión (string) en el constructor de las implementaciones.
    - Utiliza 'Dapper' para ejecutar las consultas SQL ('QueryAsync', 'ExecuteAsync', 'QueryFirstOrDefaultAsync').
  </rule_set>
  
  <rule_set name="Operaciones requeridas por repositorio">
    - 'IRestauranteRepository':
        1. Task<IEnumerable <<Restaurante>> GetAllAsync();
        2. Task<int> AddAsync(Restaurante restaurante);
    - 'IPedidoRepository':
        1. Task<int> AddPedidoConDetalleAsync(Pedido pedido, IEnumerable<DetallePedido> detalles); (Debe usar una transacción de SQL o guardar el maestro y luego recuperar el SCOPE_IDENTITY() para los detalles).
        2. Task<IEnumerable <Pedido> GetPedidosByUsuarioAsync(int idUsuario);
  </rule_set>
</technical_requirements>

<output_format>
Añade un comentario en la primera línea de cada archivo indicando dónde se estan guardando. (Ej. las interfaces en "/src/Application/Repositories/ y las implementaciones en /src/Infrastructure/Repositories/"). 
</output_format>