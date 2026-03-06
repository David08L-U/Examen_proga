<role>
Actúa como un Backend Developer Senior experto en Dapper, SQL Server y Clean Architecture en .NET 10.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Fase: Capa de Infraestructura (Infrastructure) y Capa de Aplicación.
6. Interfaces de Repositorios y sus implementaciones.
RESTRICCIÓN CRÍTICA: NO debes usar Dapper, ni Entity Framework, ni ninguna librería de terceros. Usa puramente ADO.NET clásico.
</context>

<task>
Genera las interfaces de los repositorios ('IRestauranteRepository', 'IPedidoRepository') y sus implementaciones concretas ('RestauranteRepository', 'PedidoRepository').
</task>

<technical_requirements>
  <rule_set name="Reglas de Arquitectura Limpia">
    - Las Interfaces deben devolver y recibir Entidades de Dominio puras (ej. devolver 'IEnumerable<Restaurante>').
    - Las Implementaciones deben utilizar los Mappers creados en el paso anterior para transformar entre Entidades y Modelos internamente.
  </rule_set>

  <rule_set name="Conexión SIN librerías externas (ADO.NET Clásico)">
    - Utiliza 'Microsoft.Data.SqlClient' para la conexión ('SqlConnection').
    - Inyecta la cadena de conexión (string) en el constructor de las implementaciones.
    - Utiliza estrictamente 'SqlCommand' y lee los datos usando un 'SqlDataReader' en un ciclo 'while (reader.Read())', mapeando las columnas manualmente a tus Modelos de base de datos.
  </rule_set>
  
  <rule_set name="Operaciones requeridas por repositorio">
    - 'IRestauranteRepository': GetAllAsync() y AddAsync().
    - 'IPedidoRepository': AddPedidoConDetalleAsync() (Usa una SqlTransaction clásica) y GetPedidosByUsuarioAsync().
  </rule_set>
</technical_requirements>

<output_format>
Añade un comentario en la primera línea de cada archivo indicando dónde se estan guardando. (Ej. las interfaces en "/src/Application/Repositories/ y las implementaciones en /src/Infrastructure/Repositories/"). 
</output_format>