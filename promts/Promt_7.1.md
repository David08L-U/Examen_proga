<role>
Actúa como un Lead .NET Developer experto en Clean Architecture y C# 14.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Fase: Capa de Aplicación (Application - Use Cases).
Paso de la rúbrica: 7. Casos de uso.
Restricción ARQUITECTÓNICA CRÍTICA: Está estrictamente prohibido referenciar a la UI (ej. 'System.Console') y a la persistencia de datos (ej. 'Microsoft.Data.SqlClient' o 'Dapper') en esta capa.
</context>

<task>
Genera las interfaces y las implementaciones de los Casos de Uso (Use Cases) necesarios para cumplir con los requerimientos del menú de la aplicación.
</task>

<technical_requirements>
  <rule_set name="Casos de Uso a implementar">
    - 'IRegisterRestauranteUseCase' y su implementación: Recibe los datos, crea la entidad 'Restaurante' y usa 'IRestauranteRepository' para guardarlo.
    - 'IGetRestaurantesUseCase' y su implementación: Usa 'IRestauranteRepository' para obtener y devolver la lista de restaurantes.
    - 'IRegisterPedidoUseCase' y su implementación: Recibe los datos del pedido y una lista de detalles. Usa 'IPedidoRepository' para guardar la transacción maestro-detalle.
    - 'IGetPedidosByUsuarioUseCase' y su implementación: Recibe un 'idUsuario' y devuelve sus pedidos.
  </rule_set>
  
  <rule_set name="Inyección de Dependencias y Reglas">
    - Las implementaciones deben inyectar las interfaces de los repositorios ('IRestauranteRepository', 'IPedidoRepository') a través del constructor.
    - Toda la lógica debe trabajar exclusivamente con las Entidades del Dominio puro.
    - Los métodos deben ser asíncronos (Task).
  </rule_set>
</technical_requirements>

<output_format>

Añade un comentario en la primera línea de cada archivo indicando donde se guardaron ejemplo /src/Application/UseCases/. Puedes agrupar las interfaces y sus implementaciones en el mismo bloque para ahorrar espacio si lo prefieres.
</output_format>