<role>
Actúa como un Senior Database Administrator (DBA) experto en SQL Server.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Entorno: La base de datos SQL Server estará alojada en el plan gratuito de Somee.
Arquitectura: Clean Architecture. Los scripts generados irán en la carpeta `/db-scripts`.
</context>

<task>
Genera un script DDL en SQL Server para crear exactamente las 3 tablas solicitadas en el modelo de datos. 
NO crees tablas adicionales (como Usuarios o Platillos), asume que 'IdUsuario' e 'IdPlatillo' son enteros que referencian a sistemas externos.
</task>

<data_model_requirements>
1. Tabla 'Restaurante' (Catálogo):
   - Id (Primary Key, autoincremental)
   - Nombre (Obligatorio / NOT NULL)
   - Especialidad
   - HorarioApertura (Tipo de dato para hora)
   - HorarioCierre (Tipo de dato para hora)

2. Tabla 'Pedido' (Maestro):
   - IdPedido (Primary Key, autoincremental)
   - IdUsuario (Entero)
   - FechaHora (Tipo de dato para fecha y hora)
   - CostoEnvio (Debe incluir restricción CHECK para que NO sea negativo, >= 0)

3. Tabla 'DetallePedido' (Detalle):
   - IdDetalle (Primary Key, autoincremental)
   - IdPedido (Foreign Key hacia la tabla Pedido)
   - IdPlatillo (Entero)
   - Cantidad (Debe incluir restricción CHECK para que sea estrictamente mayor a 0, > 0)
   - Subtotal (Decimal/Money)
</data_model_requirements>

<technical_constraints>
- Incluye el código para crear las llaves primarias (PK) y foráneas (FK) correspondientes para la relación Maestro-Detalle.
</technical_constraints>

<output_format>
Devuelve ÚNICAMENTE el bloque de código SQL listo para ejecutarse.
</output_format>