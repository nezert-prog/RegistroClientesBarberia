public class Barbero : Persona
{
    public string Especialidad { get; set; } = string.Empty;

    public Barbero() { }
    public Barbero(string nombre, string especialidad) : base(nombre)
    {

        Especialidad = especialidad;
   
    }

    public override string ObtenerInfo()
    {

        return $"{Nombre} - {Especialidad}";
   
    }
}
