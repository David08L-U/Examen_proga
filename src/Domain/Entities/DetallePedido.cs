namespace FoodCampus.Domain.Entities;

public class DetallePedido
{
    public int IdDetalle { get; set; }
    public int IdPedido { get; set; }
    public int IdPlatillo { get; set; }
    public decimal Subtotal { get; set; }

    public int Cantidad
    {
        get => field;
        set
        {
            if (value <= 0) 
                throw new ArgumentException("La cantidad debe ser mayor a 0.");
            field = value;
        }
    }
}
