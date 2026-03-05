<role>
Actúa como un Senior Database Administrator (DBA) experto en SQL Server.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Entorno: Base de datos SQL Server en Somee.com (límite estricto de 30 MB).
Las tablas 'Restaurante', 'Pedido' y 'DetallePedido' ya fueron creadas exitosamente usando restricciones CHECK (CostoEnvio >= 0, Cantidad > 0).
</context>

<task>
Genera un script DML (Data Manipulation Language) con sentencias INSERT para poblar las 3 tablas con información de prueba (dummy data) realista para un entorno universitario.
</task>

<technical_constraints>
  <rule_set name="Límites de Cuota (CRÍTICO)">
    - RESTRICCIÓN 1: Genera un MÁXIMO EXACTO de 15 registros para la tabla 'Restaurante'. Ni uno más.
    - RESTRICCIÓN 2: Genera un máximo de 5 registros para la tabla 'Pedido' (históricos) para no saturar la cuota de Somee.
    - RESTRICCIÓN 3: Genera entre 1 y 3 registros en 'DetallePedido' por cada 'Pedido' insertado.
  </rule_set>
  
  <rule_set name="Integridad y Tipos de Datos">
    - Inserta los valores omitiendo el ID para que SQL los autoincremente. Asegúrate de que los Foreign Keys en DetallePedido coincidan lógicamente con los Pedidos insertados (ej. asumiendo IDs del 1 al 5).
    - 'IdUsuario' e 'IdPlatillo' son simulados (usa números aleatorios como 101, 102).
    - 'CostoEnvio' nunca debe ser negativo y 'Cantidad' siempre mayor a 0.
    - Los horarios de los restaurantes deben tener formato TIME (ej. '08:00:00', '22:30:00').
  </rule_set>
</technical_constraints>

<output_format>
Devuelve ÚNICAMENTE el bloque de código SQL listo para ejecutarse en tu gestor de base de datos.
</output_format>