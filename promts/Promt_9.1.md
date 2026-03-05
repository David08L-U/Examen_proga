<role>
Actúa como un desarrollador .NET que programa Arquitectura Limpia usando "Pure DI" (Inyección manual) y ADO.NET clásico, sin usar librerías de terceros.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Necesitamos corregir un error: El proyecto actual está usando 'Dapper' y 'Microsoft.Extensions.DependencyInjection', pero el profesor AÚN NO nos ha enseñado esas librerías. 
</context>

<task>
Refactoriza la capa de 'Infrastructure' (los Repositorios) y el archivo 'Program.cs' para eliminar por completo el uso de Dapper y ServiceCollection.
</task>

<technical_requirements>
  <rule_set name="Infraestructura SIN Dapper (ADO.NET Clásico)">
    - Reescribe 'RestauranteRepository.cs' y 'PedidoRepository.cs' usando EXCLUSIVAMENTE ADO.NET tradicional ('SqlConnection', 'SqlCommand', 'SqlDataReader', 'ExecuteNonQueryAsync').
    - El mapeo de los datos desde SQL hacia los modelos debe hacerse leyendo las columnas a mano con el 'SqlDataReader'.
    - Sigue usando 'Microsoft.Data.SqlClient' (o 'System.Data.SqlClient') para la conexión, ya que es el estándar de .NET.
  </rule_set>
  
  <rule_set name="Program.cs SIN ServiceCollection (Pure DI)">
    - Elimina cualquier 'using' relacionado con 'Microsoft.Extensions.DependencyInjection'.
    - Instancia las dependencias de forma manual al inicio del archivo. Ejemplo:
      string connectionString = "[AQUÍ_PEGA_TU_CADENA_DE_CONEXION_DE_SOMEE]";
      var restauranteRepo = new RestauranteRepository(connectionString);
      var pedidoRepo = new PedidoRepository(connectionString);
      var registerRestauranteUseCase = new RegisterRestauranteUseCase(restauranteRepo);
      // ... (instanciar los demás casos de uso)
    - Mantén el menú while interactivo y los bloques try-catch exactamente como estaban, pero llamando a las instancias manuales que acabas de crear.
    - REQUISITO DEL MAESTRO: Mantén el log de inicio que usa la sintaxis no vinculada de C# 14 (ej: 'nameof(IRepository<>)').
  </rule_set>
</technical_requirements>

<output_format>
Sobreescribe los archivos 'RestauranteRepository.cs', 'PedidoRepository.cs' y 'Program.cs' con el nuevo código limpio. No uses formato markdown de explicación, solo actualiza los archivos en mi proyecto local.
</output_format>