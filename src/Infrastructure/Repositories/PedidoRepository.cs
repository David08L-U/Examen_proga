// Guardado en: /src/Infrastructure/Repositories/PedidoRepository.cs
using System.Data;
using Microsoft.Data.SqlClient;
using FoodCampus.Application.Repositories;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models;
using FoodCampus.Infrastructure.Mappers;

namespace FoodCampus.Infrastructure.Repositories;

public class PedidoRepository(string connectionString) : IPedidoRepository
{
    public async Task<int> AddPedidoConDetalleAsync(Pedido pedido, IEnumerable<DetallePedido> detalles)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    int idPedido;
                    const string sqlPedido = @"
                        INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio)
                        VALUES (@IdUsuario, @FechaHora, @CostoEnvio);
                        SELECT CAST(SCOPE_IDENTITY() as int);";

                    using (var cmdPedido = new SqlCommand(sqlPedido, connection, transaction))
                    {
                        cmdPedido.Parameters.AddWithValue("@IdUsuario", pedido.IdUsuario);
                        cmdPedido.Parameters.AddWithValue("@FechaHora", pedido.FechaHora);
                        cmdPedido.Parameters.AddWithValue("@CostoEnvio", pedido.CostoEnvio);
                        idPedido = (int)(await cmdPedido.ExecuteScalarAsync() ?? 0);
                    }

                    const string sqlDetalle = @"
                        INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal)
                        VALUES (@IdPedido, @IdPlatillo, @Cantidad, @Subtotal);";

                    foreach (var detalle in detalles)
                    {
                        using (var cmdDetalle = new SqlCommand(sqlDetalle, connection, transaction))
                        {
                            cmdDetalle.Parameters.AddWithValue("@IdPedido", idPedido);
                            cmdDetalle.Parameters.AddWithValue("@IdPlatillo", detalle.IdPlatillo);
                            cmdDetalle.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                            cmdDetalle.Parameters.AddWithValue("@Subtotal", detalle.Subtotal);
                            await cmdDetalle.ExecuteNonQueryAsync();
                        }
                    }

                    await transaction.CommitAsync();
                    return idPedido;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
    }

    public async Task<IEnumerable<Pedido>> GetPedidosByUsuarioAsync(int idUsuario)
    {
        var lista = new List<PedidoModel>();
        using (var connection = new SqlConnection(connectionString))
        {
            const string sql = "SELECT IdPedido, IdUsuario, FechaHora, CostoEnvio FROM Pedido WHERE IdUsuario = @idUsuario";
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@idUsuario", idUsuario);
                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new PedidoModel
                        {
                            IdPedido = reader.GetInt32(0),
                            IdUsuario = reader.GetInt32(1),
                            FechaHora = reader.GetDateTime(2),
                            CostoEnvio = reader.GetDecimal(3)
                        });
                    }
                }
            }
        }
        return lista.Select(m => m.ToDomain());
    }
}
