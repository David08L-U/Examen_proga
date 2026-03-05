// Guardado en: /src/Application/UseCases/RegisterPedidoUseCase.cs
using FoodCampus.Application.Repositories;
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.UseCases;

public interface IRegisterPedidoUseCase
{
    Task<int> ExecuteAsync(Pedido pedido, IEnumerable<DetallePedido> detalles);
}

public class RegisterPedidoUseCase(IPedidoRepository repository) : IRegisterPedidoUseCase
{
    public async Task<int> ExecuteAsync(Pedido pedido, IEnumerable<DetallePedido> detalles)
    {
        return await repository.AddPedidoConDetalleAsync(pedido, detalles);
    }
}
