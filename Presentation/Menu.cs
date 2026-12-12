public class Menu
{
    private readonly GestorServicios _gestor = new GestorServicios();
    public void Mostrar()
    {

        Console.WriteLine("\n=== BARBERIA ===");
        Console.WriteLine("1. Registrar un nuevo servicio");
        Console.WriteLine("2. Editar servicio");
        Console.WriteLine("3. Listar todos los servicios");
        Console.WriteLine("4. Buscar servicio");
        Console.WriteLine("5. Eliminar servicio");
        Console.WriteLine("6. Salir");
        Console.Write("Seleccione una opcion: ");

    }

    private int LeerEntero(string mensaje)
    {
        while (true)
        {
            try
            {
                Console.Write(mensaje);
                return Convert.ToInt32(Console.ReadLine());
            }

            catch (FormatException)
            {
                Console.WriteLine("Error: debe escribir un numero entero.");
            }

            catch (OverflowException)
            {
                Console.WriteLine("Error: el numero no es valido.");
            }
        }
    }

    private string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim();

            if (texto != "")
            {
                return texto;
            }

            Console.WriteLine("Error: este campo no puede estar vacio.");
        }
    }

    private string LeerOpcional(string campo, string actual)
    {
        Console.Write($"{campo} ({actual}): ");
        string texto = (Console.ReadLine() ?? "").Trim();

        if (texto == "")
        {
            return actual;
        }

        return texto;
    }

    private decimal LeerPrecio(string mensaje)
    {
        while (true)
        {
            try
            {
                Console.Write(mensaje);
                decimal precio = Convert.ToDecimal(Console.ReadLine());

                if (precio > 0)
                {
                    return precio;
                }

                Console.WriteLine("Error: el precio debe ser mayor que 0.");
            }

            catch (FormatException)
            {
                Console.WriteLine("Error: debe escribir un numero valido.");
            }

            catch (OverflowException)
            {
                Console.WriteLine("Error: el numero es demasiado grande.");
            }
        }
    }

    private void MostrarBarberos()
    {
       Console.WriteLine("Barberos existentes:");

        foreach (var barbero in _gestor.ObtenerBarberos())
        {

            Console.WriteLine($" {barbero.Id}. {barbero.ObtenerInfo()}");

        }
    }

    private void MostrarEncabezado()
    {

        Console.WriteLine("ID   Cliente        Telefono     Correo                 Barbero        Servicio       Precio    Fecha");
        Console.WriteLine("====================================================================================================");

    }

    private void MostrarFila(Servicio s)
    {

        Console.WriteLine($"{s.Id,-4} {s.Cliente.Nombre,-14} {s.Cliente.Telefono,-12} {s.Cliente.Correo,-22} {s.Barbero.Nombre,-14} {s.Descripcion,-14} {s.Precio,-9} {s.Fecha}");
    
    }

    public void Registrar()
    {
        Console.WriteLine("\n=== REGISTRAR SERVICIO ===");
        Console.WriteLine("-- Datos del nuevo cliente --");
       string nombre = LeerTexto("Nombre del cliente: ");
        string telefono = LeerTexto("Telefono: ");
        string correo = LeerTexto("Correo: ");
        Cliente cliente = new Cliente(nombre, telefono, correo);

        Console.WriteLine("-- Barbero que atiende --");
        MostrarBarberos();
        Barbero? barbero = _gestor.BuscarBarbero(LeerEntero("Digite el ID del barbero: "));

        while (barbero == null)
        {

            Console.WriteLine("Barbero no encontrado.");
            barbero = _gestor.BuscarBarbero(LeerEntero("Digite el ID del barbero: "));
       
        }

        Console.WriteLine("-- Datos del servicio --");
        string descripcion = LeerTexto("Descripcion del servicio: ");
        decimal precio = LeerPrecio("Precio: ");
        string fecha = LeerTexto("Fecha: ");

        Servicio servicio = _gestor.Registrar(cliente, barbero, descripcion, precio, fecha);
        Console.WriteLine($"Servicio registrado con ID: {servicio.Id}");

    }

    public void Editar()
    {
        Console.WriteLine("\n=== EDITAR SERVICIO ===");

        if (!_gestor.HayServicios())
        {

            Console.WriteLine("No hay servicios para editar.");
            return;

        }

        Servicio? servicio = _gestor.Buscar(LeerEntero("Digite el ID del servicio que desea editar: "));

        if (servicio == null)
        {

            Console.WriteLine("ID no encontrado.");
            return;

        }
        Console.WriteLine($"Cliente actual: {servicio.Cliente.ObtenerInfo()}");
        Console.WriteLine("Deje el campo vacio y presione Enter para mantener el valor actual.");
        servicio.Cliente.Nombre = LeerOpcional("Nombre del cliente", servicio.Cliente.Nombre);
        servicio.Cliente.Telefono = LeerOpcional("Telefono", servicio.Cliente.Telefono);
        servicio.Cliente.Correo = LeerOpcional("Correo", servicio.Cliente.Correo);
        servicio.Descripcion = LeerOpcional("Descripcion", servicio.Descripcion);

        try
        {
            decimal valor = Convert.ToDecimal(LeerOpcional("Precio", servicio.Precio.ToString()));

            if (valor > 0)
            {

                servicio.Precio = valor;
          
            }
            else
            {

                Console.WriteLine("El precio debe ser mayor que 0.");
          
            }
        }
        catch (FormatException)
        {

            Console.WriteLine("Precio no valido. Se mantiene el actual.");
       
        }
        catch (OverflowException)
        {
            Console.WriteLine("Precio no valido. Se mantiene el actual.");
        
        }

        servicio.Fecha = LeerOpcional("Fecha", servicio.Fecha);

        MostrarBarberos();
        int nuevoBarberoId = LeerEntero($"Nuevo ID de barbero (actual: {servicio.Barbero.Id}, 0 para mantener): ");
        if (nuevoBarberoId != 0)
        {
            var nuevoBarbero = _gestor.BuscarBarbero(nuevoBarberoId);

            if (nuevoBarbero != null)
            {

                servicio.Barbero = nuevoBarbero;
            }
            else
            {

                Console.WriteLine("Barbero no encontrado. Se mantiene el actual.");
           
            }
        }

        _gestor.GuardarCambios();
        Console.WriteLine("¡Servicio actualizado exitosamente!");
    }

    public void Listar()
    {
        Console.WriteLine("\n=== LISTADO DE SERVICIOS ===");
        var servicios = _gestor.Listar();

        if (servicios.Count == 0)
        {

            Console.WriteLine("No hay servicios registrados.");
            return;
      
        }

        MostrarEncabezado();

        foreach (var servicio in servicios)
        {

            MostrarFila(servicio);
        }
    }

    public void Buscar()
    {
        Console.WriteLine("\n=== BUSCAR SERVICIO ===");

        if (!_gestor.HayServicios())
        {
            Console.WriteLine("No hay servicios registrados.");
            return;
        }

        Console.WriteLine("1. Por ID");
        Console.WriteLine("2. Por nombre del cliente");
        Console.WriteLine("3. Por nombre del barbero");
        Console.WriteLine("4. Por descripcion");
        int criterio = LeerEntero("Elija un criterio: ");
        List<Servicio> resultados = new List<Servicio>();

        if (criterio == 1)
        {

            Servicio? servicio = _gestor.Buscar(LeerEntero("Digite el ID: "));

            if (servicio != null)
            {

                resultados.Add(servicio);
            }
        }
        else if (criterio >= 2 && criterio <= 4)
        {

            resultados = _gestor.Buscar(LeerTexto("Escriba lo que desea buscar: "), criterio);
        }
        else
        {

            Console.WriteLine("Criterio no valido.");
            return;
        }

        if (resultados.Count == 0)
        {

            Console.WriteLine("No se encontraron resultados.");
            return;
        }

        MostrarEncabezado();

        foreach (var servicio in resultados)
        {

            MostrarFila(servicio);
        }
    }

    public void Eliminar()
    {
      Console.WriteLine("\n=== ELIMINAR SERVICIO ===");

        if (!_gestor.HayServicios())
        {

            Console.WriteLine("No hay servicios para eliminar.");
            return;
      
        }

        Servicio? servicio = _gestor.Buscar(LeerEntero("Digite el ID del servicio que desea eliminar: "));

        if (servicio == null)
        {
             Console.WriteLine("ID no encontrado.");
            return;
        }

        MostrarEncabezado();
        MostrarFila(servicio);
        Console.WriteLine("¿Esta seguro de eliminarlo?");
        Console.WriteLine("1. Si");
        Console.WriteLine("2. No");
        int confirmacion = LeerEntero("Su opcion: ");

        if (confirmacion == 1)
        {

            _gestor.Eliminar(servicio);
            Console.WriteLine("¡Servicio eliminado exitosamente!");
       
        }
        else
        {

            Console.WriteLine("Operacion cancelada.");
        }
    }
}
