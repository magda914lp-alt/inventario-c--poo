public class Producto
{
    public string Codigo { get; set; }
    public string Nombre { get; set; }
    public double Precio { get; set; }
    public int Existencia { get; set; }

    public Producto(string codigo, string nombre, double precio, int existencia)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
        Existencia = existencia;
    }

    public void CambiarPrecio(double nuevoPrecio)
    {
        Precio = nuevoPrecio;
    }

    public void DescontarExistencia(int cantidad)
    {
        Existencia = Existencia - cantidad;
    }

    public void AumentarExistencia(int cantidad)
    {
        Existencia = Existencia + cantidad;
    }
}