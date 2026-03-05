<role>
Actúa como un Arquitecto de Software Senior experto en C# 14, .NET 10 y Clean Architecture.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Fase: Capa de Dominio (Domain).
Restricción estricta: Esta capa es el núcleo del sistema y NO debe tener NINGUNA dependencia externa (cero Entity Framework, cero Dapper, cero SQL). Solo código C# puro.
</context>

<task>
Genera las clases de entidad para 'Restaurante', 'Pedido' y 'DetallePedido' basándote en el modelo de base de datos. Debes aplicar obligatoriamente las características modernas de C# 14 .
</task>

<technical_requirements>
  <rule_set name="C# 14: Palabra clave 'field' (OBLIGATORIO)">
    - Utiliza la nueva característica 'field' de C# 14 dentro de los descriptores de acceso (set) de las propiedades para validar las reglas de negocio de manera limpia, sin declarar campos privados de respaldo (backing fields).
    - En la entidad 'Pedido': Valida que 'CostoEnvio' no sea negativo (>= 0). Si lo es, lanza una ArgumentException.
    - En la entidad 'DetallePedido': Valida que 'Cantidad' sea estrictamente mayor a 0 (> 0). Si no lo es, lanza una ArgumentException.
  </rule_set>
  
  <rule_set name="C# 14: Miembros de extensión (OBLIGATORIO)">
    - Crea una clase estática separada llamada 'RestauranteExtensions' e implementa una propiedad de extensión (Extension property) que determine si un restaurante está abierto actualmente.
    - La lógica debe comparar la hora actual del sistema usando 'TimeOnly.FromDateTime(DateTime.Now)' con 'HorarioApertura' y 'HorarioCierre'.
  </rule_set>

  <rule_set name="Tipos de Datos y Diseño">
    - Para los horarios en la entidad 'Restaurante', utiliza el tipo 'TimeOnly'.
    - Para la fecha en 'Pedido', utiliza 'DateTime'.
  </rule_set>
</technical_requirements>

<output_format>

deben guardarse en la carpeta /src/Domain/Entities/' o /src/Domain/Extensions/.
</output_format>