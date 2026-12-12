public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public Persona() { }
    public Persona(string nombre)
    {

        Nombre = nombre;
   
    }
    public abstract string ObtenerInfo();
}
