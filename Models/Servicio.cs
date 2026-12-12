public class Servicio
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int BarberoId { get; set; }
    public Barbero Barbero { get; set; } = null!;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public string Fecha { get; set; } = string.Empty;


    public Servicio() { }
    public Servicio(Cliente cliente, Barbero barbero, string descripcion, decimal precio, string fecha)
    {

        Cliente = cliente;
        Barbero = barbero;
        Descripcion = descripcion;
        Precio = precio;
        Fecha = fecha;

    }
}
