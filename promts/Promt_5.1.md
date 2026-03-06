<role>
Actúa como un Senior .NET Developer experto en Clean Architecture y C# 14.
</role>

<context>
Proyecto: "FoodCampus" - Sistema de Delivery Universitario.
Fase: Capa de Infraestructura (Infrastructure).
 Mappers/Transformadores de Objetos.
Tenemos las Entidades puras en el 'Domain' y los Modelos anémicos de Dapper en 'Infrastructure'. Necesitamos el puente traductor entre ellos.
</context>

<task>
Crea clases estáticas con Métodos de Extensión (Extension Methods) que actúen como Mappers (Transformadores) para convertir los Modelos de Base de Datos hacia Entidades de Dominio, y viceversa.
</task>

<technical_requirements>
  <rule_set name="Mapeo Bidireccional (Extension Methods)">
    - Crea las clases estáticas 'RestauranteMapper', 'PedidoMapper' y 'DetallePedidoMapper'.
    - Implementa un método 'ToDomain()' en cada clase que convierta el Modelo de base de datos (ej. RestauranteModel) hacia la Entidad pura (Restaurante).
    - Implementa un método 'ToModel()' en cada clase que convierta de la Entidad pura hacia el Modelo de base de datos (muy útil para preparar los datos antes de un INSERT).
  </rule_set>
  
  <rule_set name="Integridad y Conversión de Tipos">
    - Asegúrate de que los mappers manejen correctamente la conversión de tipos si es necesario (por ejemplo, si SQL devuelve un TimeSpan, conviértelo limpiamente a TimeOnly para el Dominio).
    - Al mapear hacia el Dominio, se invocarán los validadores (la palabra clave 'field' que implementamos antes). El código del mapper debe simplemente instanciar la entidad e inyectar las propiedades.
  </rule_set>
</technical_requirements>

<output_format>
deben guardarse en la carpeta `/src/Infrastructure/Mappers/`. 
</output_format>