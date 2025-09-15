using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaPresentacio
{
    public class VistaCliente
    {

        public void MenuCliente()
        {
            int Opc;
            do
            {
                Console.Clear();
                ;
                Console.SetCursorPosition(20, 6); Console.Write("1. Ver Productos Disponibles");
                Console.SetCursorPosition(20, 8); Console.Write("2. Hacer Pedido");
                Console.SetCursorPosition(20, 10); Console.Write("3. Ver mis pedidos");
                Console.SetCursorPosition(20, 12); Console.Write("4. Cancelar Mis Pedidos ");
                Console.SetCursorPosition(20, 22); Console.Write("0. Salir");


                Console.SetCursorPosition(20, 20); Console.Write("Seleccione Una opcion: ");

                Console.SetCursorPosition(44, 20); Opc = int.Parse(Console.ReadLine());

                switch (Opc)
                {
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                    case 0:
                        break;
                    default:
                        Console.WriteLine("Opcion Incorrecta");
                        break;
                }



            } while (Opc != 0);



        }
    }
}
