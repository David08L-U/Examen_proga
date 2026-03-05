using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models;

namespace FoodCampus.Infrastructure.Mappers;

public static class PedidoMapper
{
    public static Pedido ToDomain(this PedidoModel model) => new()
    {
        IdPedido = model.IdPedido,
        IdUsuario = model.IdUsuario,
        FechaHora = model.FechaHora,
        CostoEnvio = model.CostoEnvio
    };

    public static PedidoModel ToModel(this Pedido entity) => new()
    {
        IdPedido = entity.IdPedido,
        IdUsuario = entity.IdUsuario,
        FechaHora = entity.FechaHora,
        CostoEnvio = entity.CostoEnvio
    };
}
