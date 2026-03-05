// Guardado en: /src/Application/UseCases/RegisterRestauranteUseCase.cs
using FoodCampus.Application.Repositories;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public interface IRegisterRestauranteUseCase
{
    Task<int> ExecuteAsync(Restaurante restaurante);
}

public class RegisterRestauranteUseCase(IRestauranteRepository repository) : IRegisterRestauranteUseCase
{
    public async Task<int> ExecuteAsync(Restaurante restaurante)
    {
        return await repository.AddAsync(restaurante);
    }
}
