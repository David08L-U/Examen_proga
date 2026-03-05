// Guardado en: /src/Infrastructure/Repositories/RestauranteRepository.cs
using System.Data;
using Microsoft.Data.SqlClient;
using FoodCampus.Application.Repositories;
using FoodCampus.Domain.Entities;
using FoodCampus.Infrastructure.Models;
using FoodCampus.Infrastructure.Mappers;

namespace FoodCampus.Infrastructure.Repositories;

public class RestauranteRepository(string connectionString) : IRestauranteRepository
{
    public async Task<IEnumerable<Restaurante>> GetAllAsync()
    {
        var lista = new List<RestauranteModel>();
        using (var connection = new SqlConnection(connectionString))
        {
            const string sql = "SELECT Id, Nombre, Especialidad, HorarioApertura, HorarioCierre FROM Restaurante";
            using (var command = new SqlCommand(sql, connection))
            {
                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new RestauranteModel
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Especialidad = reader.IsDBNull(2) ? null : reader.GetString(2),
                            HorarioApertura = TimeOnly.FromTimeSpan(reader.GetTimeSpan(3)),
                            HorarioCierre = TimeOnly.FromTimeSpan(reader.GetTimeSpan(4))
                        });
                    }
                }
            }
        }
        return lista.Select(m => m.ToDomain());
    }

    public async Task<int> AddAsync(Restaurante restaurante)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            const string sql = @"
                INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre)
                VALUES (@Nombre, @Especialidad, @HorarioApertura, @HorarioCierre);
                SELECT CAST(SCOPE_IDENTITY() as int);";
            
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Nombre", restaurante.Nombre);
                command.Parameters.AddWithValue("@Especialidad", (object?)restaurante.Especialidad ?? DBNull.Value);
                command.Parameters.AddWithValue("@HorarioApertura", restaurante.HorarioApertura.ToTimeSpan());
                command.Parameters.AddWithValue("@HorarioCierre", restaurante.HorarioCierre.ToTimeSpan());

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();
                return result != null ? (int)result : 0;
            }
        }
    }
}
