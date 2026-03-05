<role>
Actúa como un Backend Developer Senior experto en Dapper y Clean Architecture en .NET 10.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Fase: Capa de Infraestructura (Infrastructure).
Clases/Modelos de Dapper para Base de Datos.
Ya tenemos nuestras tablas en SQL Server y nuestras entidades puras en la capa Domain. Ahora necesitamos los modelos de datos anémicos (POCOs) que Dapper usará para mapear exactamente las columnas de la base de datos de Somee.com.
</context>

<task>
Genera las clases modelo de Dapper para 'RestauranteModel', 'PedidoModel' y 'DetallePedidoModel'.
</task>

<technical_requirements>
  <rule_set name="Mapeo exacto SQL-Dapper">
    - Las propiedades de estas clases deben llamarse EXACTAMENTE igual que las columnas de las tablas SQL:
      * Restaurante: Id, Nombre, Especialidad, HorarioApertura, HorarioCierre.
      * Pedido: IdPedido, IdUsuario, FechaHora, CostoEnvio.
      * DetallePedido: IdDetalle, IdPedido, IdPlatillo, Cantidad, Subtotal.
  </rule_set>
  
  <rule_set name="Reglas de Arquitectura Limpia">
    - Estas clases son simples contenedores de datos. NO deben tener ninguna lógica de validación, ni constructores complejos, ni usar la palabra clave 'field' que usamos en el Dominio. Son 100% anémicas.
    - Utiliza los tipos de datos primitivos de C# que mejor mapeen con SQL (ej. 'TimeSpan' o 'TimeOnly' para la hora, 'DateTime' para fechas, 'decimal' para moneda, 'int' para IDs).
  </rule_set>
</technical_requirements>

<output_format>

que deben guardarse en la carpeta `/src/Infrastructure/Models/`. 
</output_format>