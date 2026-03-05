using FoodCampus.Domain.Entities;

namespace FoodCampus.Domain.Extensions;

public static class RestauranteExtensions
{
    public static bool EstaAbierto(this Restaurante restaurante)
    {
        var ahora = TimeOnly.FromDateTime(DateTime.Now);
        
        if (restaurante.HorarioApertura < restaurante.HorarioCierre)
        {
            return ahora >= restaurante.HorarioApertura && ahora <= restaurante.HorarioCierre;
        }
        
        return ahora >= restaurante.HorarioApertura || ahora <= restaurante.HorarioCierre;
    }
}
