public class Cliente : Persona
{
    public string Telefono { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;

    public Cliente() { }
    public Cliente(string nombre, string telefono, string correo) : base(nombre)
    {

        Telefono = telefono;
        Correo = correo;
   
    }

    public override string ObtenerInfo()
    {

        return $"{Nombre} - {Telefono} - {Correo}";
   
    }
}
