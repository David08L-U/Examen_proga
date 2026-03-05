using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models;

namespace FoodCampus.Infrastructure.Mappers;

public static class RestauranteMapper
{
    public static Restaurante ToDomain(this RestauranteModel model) => new()
    {
        Id = model.Id,
        Nombre = model.Nombre,
        Especialidad = model.Especialidad,
        HorarioApertura = model.HorarioApertura,
        HorarioCierre = model.HorarioCierre
    };

    public static RestauranteModel ToModel(this Restaurante entity) => new()
    {
        Id = entity.Id,
        Nombre = entity.Nombre,
        Especialidad = entity.Especialidad,
        HorarioApertura = entity.HorarioApertura,
        HorarioCierre = entity.HorarioCierre
    };
}
