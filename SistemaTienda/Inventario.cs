using System;
using System.Collections.Generic;

public class Inventario
{
    public List<Producto> Productos { get; set; }

    public Inventario()
    {
        Productos = new List<Producto>();
    }

    public void AgregarProducto(Producto producto)
    {
        Productos.Add(producto);
    }

    public void ListarProductos()
    {
        if (Productos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados en el inventario.");
        }
        else
        {
            foreach (Producto producto in Productos)
            {
                Console.WriteLine("Código: " + producto.Codigo);
                Console.WriteLine("Nombre: " + producto.Nombre);
                Console.WriteLine("Precio: $" + producto.Precio);
                Console.WriteLine("Existencia: " + producto.Existencia);
                Console.WriteLine("-----------------------------");
            }
        }
    }

    public Producto BuscarProducto(string codigo)
    {
        foreach (Producto producto in Productos)
        {
            if (producto.Codigo == codigo)
            {
                return producto;
            }
        }

        return null;
    }
} 