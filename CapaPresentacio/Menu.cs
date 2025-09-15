using CapaPresentacio;
using System;

namespace CapaPresentacion
{
    public class Menu
    {
        public void MenuPrincipal()
        {
            int opc;

            do
            {
                Console.Clear();
                Console.SetCursorPosition(20, 6); Console.Write("1. Propietario");
                Console.SetCursorPosition(20, 8); Console.Write("2. Cliente");
                Console.SetCursorPosition(20, 10); Console.Write("0. Salir");

                Console.SetCursorPosition(20, 20); Console.Write("Seleccione una opción: ");
                Console.SetCursorPosition(44, 20);
                opc = int.Parse(Console.ReadLine());

                switch (opc)
                {
                    case 1:
                        VistaPropietario vistaPropietario = new VistaPropietario();
                        vistaPropietario.MenuPropietario();
                        break;
                    case 2:
                        VistaCliente vistaCliente = new VistaCliente();
                        vistaCliente.MenuCliente();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida, intente de nuevo.");
                        Console.ReadKey();
                        break;
                }

            } while (opc != 0);
        }
    }
}
