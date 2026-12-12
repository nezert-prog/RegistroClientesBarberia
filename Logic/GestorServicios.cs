using Microsoft.EntityFrameworkCore;

public class GestorServicios
{
    private readonly ApplicationDbContext _context;
    public GestorServicios()
    {

       _context = new ApplicationDbContext();
       _context.Database.EnsureCreated();

        if (!_context.Barberos.Any())
        {

           _context.Barberos.AddRange(
              new Barbero("Pedro Santos", "Cortes clasicos"),
              new Barbero("Luis Martinez", "Fade y degradados"),
              new Barbero("Miguel Rosario", "Barba y bigote"),
               new Barbero("Andres Peña", "Diseños y lineas"),
              new Barbero("Jose Almonte", "Cortes infantiles")
           
                );
           _context.SaveChanges();
        }
    }

    public List<Barbero> ObtenerBarberos()
    {

     return _context.Barberos.ToList();
   
    }

    public Barbero? BuscarBarbero(int id)
    {

     return _context.Barberos.Find(id);
   
    }

    public bool HayServicios()
    {

      return _context.Servicios.Any();
   
    }

    public Servicio Registrar(Cliente cliente, Barbero barbero, string descripcion, decimal precio, string fecha)
    {

        Servicio servicio = new Servicio(cliente, barbero, descripcion, precio, fecha);
        _context.Servicios.Add(servicio);
        _context.SaveChanges();
        return servicio;
   
    }

    public List<Servicio> Listar()
    {

       return _context.Servicios
          .Include(s => s.Cliente)
          .Include(s => s.Barbero)
          .ToList();
   
    }

    public Servicio? Buscar(int id)
    {

        return _context.Servicios
            .Include(s => s.Cliente)
            .Include(s => s.Barbero)
            .FirstOrDefault(s => s.Id == id);
   
    }

    public List<Servicio> Buscar(string texto, int criterio)
    {
        texto = texto.ToLower();
        var consulta = _context.Servicios
            .Include(s => s.Cliente)
            .Include(s => s.Barbero)
            .AsQueryable();

        List<Servicio> resultados = criterio switch
        {

            2 => consulta.Where(s => s.Cliente.Nombre.ToLower().Contains(texto)).ToList(),
            3 => consulta.Where(s => s.Barbero.Nombre.ToLower().Contains(texto)).ToList(),
            _ => consulta.Where(s => s.Descripcion.ToLower().Contains(texto)).ToList()
       
        };

        return resultados;

    }

    public void GuardarCambios()
    {

        _context.SaveChanges();
    }

    public void Eliminar(Servicio servicio)
    {

        _context.Servicios.Remove(servicio);
        _context.SaveChanges();
    }


}
