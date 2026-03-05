// Guardado en: /src/Application/Repositories/IPedidoRepository.cs
using FoodCampus.Domain.Entities;

namespace FoodCampus.Application.Repositories;

public interface IPedidoRepository
{
    Task<int> AddPedidoConDetalleAsync(Pedido pedido, IEnumerable<DetallePedido> detalles);
    Task<IEnumerable<Pedido>> GetPedidosByUsuarioAsync(int idUsuario);
}
