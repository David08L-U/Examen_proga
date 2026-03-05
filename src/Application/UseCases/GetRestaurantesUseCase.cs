// Guardado en: /src/Application/UseCases/GetRestaurantesUseCase.cs
using FoodCampus.Application.Repositories;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public interface IGetRestaurantesUseCase
{
    Task<IEnumerable<Restaurante>> ExecuteAsync();
}

public class GetRestaurantesUseCase(IRestauranteRepository repository) : IGetRestaurantesUseCase
{
    public async Task<IEnumerable<Restaurante>> ExecuteAsync()
    {
        return await repository.GetAllAsync();
    }
}
