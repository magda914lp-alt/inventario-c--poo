using System;

class Program
{
    static void Main(string[] args)
    {
        Inventario inventario = new Inventario();

        int opcion = 0;

        while (opcion != 5)
        {
            Console.WriteLine("SISTEMA DE INVENTARIO");
            Console.WriteLine("1. Dar de alta producto");
            Console.WriteLine("2. Consultar inventario");
            Console.WriteLine("3. Comprar o surtir producto");
            Console.WriteLine("4. Vender producto");
            Console.WriteLine("5. Salir");
            Console.Write("Elige una opción: ");

            opcion = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("DAR DE ALTA PRODUCTO");

                    Console.Write("Código del producto: ");
                    string codigo = Console.ReadLine();

                    Console.Write("Nombre del producto: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Precio del producto: ");
                    double precio = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Existencia inicial: ");
                    int existencia = Convert.ToInt32(Console.ReadLine());

                    Producto nuevoProducto = new Producto(codigo, nombre, precio, existencia);

                    inventario.AgregarProducto(nuevoProducto);

                    Console.WriteLine("Producto agregado correctamente.");
                    break;

                case 2:
                    Console.WriteLine("CONSULTAR INVENTARIO");

                    inventario.ListarProductos();
                    break;

                case 3:
                    Console.WriteLine("COMPRAR O SURTIR PRODUCTO");

                    Console.Write("Código del producto: ");
                    string codigoSurtir = Console.ReadLine();

                    Producto productoSurtir = inventario.BuscarProducto(codigoSurtir);

                    if (productoSurtir != null)
                    {
                        Console.Write("Cantidad a aumentar: ");
                        int cantidadAumentar = Convert.ToInt32(Console.ReadLine());

                        productoSurtir.AumentarExistencia(cantidadAumentar);

                        Console.WriteLine("Nueva existencia: " + productoSurtir.Existencia);
                    }
                    else
                    {
                        Console.WriteLine("El producto no fue encontrado.");
                    }

                    break;

                case 4:
                    Console.WriteLine("VENDER PRODUCTO");

                    Console.Write("Código del producto: ");
                    string codigoVender = Console.ReadLine();

                    Producto productoVender = inventario.BuscarProducto(codigoVender);

                    if (productoVender != null)
                    {
                        Console.Write("Cantidad a vender: ");
                        int cantidadVender = Convert.ToInt32(Console.ReadLine());

                        productoVender.DescontarExistencia(cantidadVender);

                        Console.WriteLine("Nueva existencia: " + productoVender.Existencia);
                    }
                    else
                    {
                        Console.WriteLine("El producto no fue encontrado.");
                    }

                    break;

                case 5:
                    Console.WriteLine("Gracias por usar el sistema de inventario.");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            Console.WriteLine();
        }
    }
}