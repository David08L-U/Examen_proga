// Guardado en: /src/Application/UseCases/GetPedidosByUsuarioUseCase.cs
using FoodCampus.Application.Repositories;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public interface IGetPedidosByUsuarioUseCase
{
    Task<IEnumerable<Pedido>> ExecuteAsync(int idUsuario);
}

public class GetPedidosByUsuarioUseCase(IPedidoRepository repository) : IGetPedidosByUsuarioUseCase
{
    public async Task<IEnumerable<Pedido>> ExecuteAsync(int idUsuario)
    {
        return await repository.GetPedidosByUsuarioAsync(idUsuario);
    }
}
