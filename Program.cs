Menu menu = new Menu();
bool wantToContinue = true;


while (wantToContinue)
{
    menu.Mostrar();
    try
    {
        int chosenOption = Convert.ToInt32(Console.ReadLine());

        switch (chosenOption)
        {
          case 1:
              menu.Registrar();
              break;
          case 2:
              menu.Editar();
              break;
          case 3:
             menu.Listar();
              break;
          case 4:
              menu.Buscar();
              break;
          case 5:
              menu.Eliminar();
              break;
          case 6:
              wantToContinue = false;
              Console.WriteLine("Cerrando programa..");
              break;
          default:
                Console.WriteLine("Opcion no valida, intente nuevamente.");
                break;

        }

    }
    catch (FormatException)
    {
        Console.WriteLine("Error: debe escribir un numero.");
    }

    catch (OverflowException)
    {
        Console.WriteLine("Error: el numero no es valido.");
    }
}
