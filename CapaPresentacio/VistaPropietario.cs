using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaPresentacion
{
    public class VistaPropietario
    {


        public void MenuPropietario()
        {
            int Opc;
            do {
                Console.Clear();
                Console.SetCursorPosition(20, 4);Console.Write("GESTION DEL PROPIETARIO");
                Console.SetCursorPosition(20, 6);Console.Write("1. Agregar Productos");
                Console.SetCursorPosition(20, 8);Console.Write("2. Eliminar Productos");
                Console.SetCursorPosition(20, 10);Console.Write("3. Actualizar Producto");
                Console.SetCursorPosition(20, 12);Console.Write("4. Lista De Productos ");
                Console.SetCursorPosition(20, 14);Console.Write("5. Productos Casi Agotados");
                Console.SetCursorPosition(20, 16);Console.Write("6. Consultar Pedidos");
                Console.SetCursorPosition(20, 18);Console.Write("7. Productos Mas Vendidos");
                Console.SetCursorPosition(20, 20);Console.Write("8. Reporte De Ventas");
                Console.SetCursorPosition(20, 22);Console.Write("0. Salir");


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
                    case 5:
                        break;
                    case 6:
                        break;
                    case 7:
                        break;
                    case 8:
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
