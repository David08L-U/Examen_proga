<role>
Actúa como un Lead .NET Developer experto en aplicaciones de Consola, C# 14 y Clean Architecture.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Fase: Capa de Presentación (API Consola - Program.cs).
8. Menú de la capa de presentación.
Restricción estricta de arquitectura: Está PROHIBIDO referenciar a la capa 'Infrastructure' directamente con directivas 'using' en este archivo. Todo se resuelve por Inyección de Dependencias interactuando solo con 'Application'.
</context>

<task>
Genera el código completo de 'Program.cs' (usando Top-level statements de C#). Debe instanciar manualmente las dependencias, inyectar la cadena de conexión real y dibujar el menú interactivo en un ciclo while.
</task>

<technical_requirements>
  <rule_set name="Pure DI y C# 14">
    - Crea la variable 'connectionString' y asígnale EXACTAMENTE este valor : `workstation id=Test_Utm_ldcc.mssql.somee.com;packet size=4096;user id=UTM_LD;pwd=12345678;data source=Test_Utm_ldcc.mssql.somee.com;persist security info=False;initial catalog=Test_Utm_ldcc;TrustServerCertificate=True`
    - Instancia las dependencias manualmente. Ejemplo: var restauranteRepo = new RestauranteRepository(connectionString); var registerUseCase = new RegisterRestauranteUseCase(restauranteRepo);'
    - REQUISITO DE EXAMEN (Unbound generics): Para configurar un log de inicio simulado, debes utilizar ESTRICTAMENTE la sintaxis no vinculada de C# 14 con el operador nameof (ejemplo exacto: `Console.WriteLine($"[LOG] Iniciando sistema y registrando dependencias como {nameof(IRepository<>)}...");`).
  </rule_set>
  
  <rule_set name="Menú y Resiliencia (Captura defensiva de errores)">
    - Implementa un menú interactivo con las opciones: 1. Registrar restaurante, 2. Consultar restaurantes, 3. Registrar pedido, 4. Consultar pedidos, 5. Salir.
    - Si el usuario teclea letras en lugar de números, la aplicación NO debe cerrarse. Usa ciclos con 'int.TryParse'.
    - Envuelve la invocación de los Casos de Uso en bloques 'try-catch'. Atrapa excepciones, imprime su mensaje en rojo y regresa el color a gris.
  </rule_set>
</technical_requirements>

<output_format>
Devuelve ÚNICAMENTE el bloque de código C# completo para 'Program.cs'.
El código debe sobreescribir el archivo 'Program.cs' que se encuentra en la raíz del proyecto. 