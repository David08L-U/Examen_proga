// Guardado en: /src/Application/Repositories/IRestauranteRepository.cs
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Repositories;

public interface IRestauranteRepository
{
    Task<IEnumerable<Restaurante>> GetAllAsync();
    Task<int> AddAsync(Restaurante restaurante);
}
