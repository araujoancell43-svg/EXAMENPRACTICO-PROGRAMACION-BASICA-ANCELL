using System;

namespace ConsoleApp16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Segundo examen parcial de Ancell Araujo");

            productoElectronico laptop = new productoElectronico("Laptop", 1001, 45000, 5, 12);
            productoAlimento arroz = new productoAlimento("Arroz", 2001, 2000, 10, "12/12/2026");

            Console.WriteLine("Producto Electronico");
            laptop.MostrarProducto();
            Console.WriteLine("Garantia: " + laptop.GarantiaMeses + " meses");
            Console.WriteLine("Impuesto: " + laptop.CalcularImpuesto());

            Console.WriteLine("Producto Alimento");
            arroz.MostrarProducto();
            Console.WriteLine("Fecha vencimiento: " + arroz.FechaVencimiento);
            Console.WriteLine("Impuesto: " + arroz.CalcularImpuesto());
        }
    }

    // clase base productosh
    public class productos
    {
        private string nombre;
        private int codigo;
        private double precio;
        private int cantidad;

        public productos(string nombre, int codigo, double precio, int cantidad)
        {
            this.nombre = nombre;
            this.codigo = codigo;
            this.precio = precio;
            this.cantidad = cantidad;
        }

        public string Nombre { get { return nombre; } set { nombre = value; } }
        public int Codigo { get { return codigo; } set { codigo = value; } }
        public double Precio { get { return precio; } set { precio = value; } }
        public int Cantidad { get { return cantidad; } set { cantidad = value; } }

        public void MostrarProducto()
        {
            Console.WriteLine("Producto: " + nombre);
            Console.WriteLine("Codigo: " + codigo);
            Console.WriteLine("Precio: " + precio);
            Console.WriteLine("Cantidad: " + cantidad);
        }

        public virtual double CalcularImpuesto()
        {
            return 0;
        }
    }

    // Clase producto electronico
    public class productoElectronico : productos
    {
        public int GarantiaMeses { get; set; }

        public productoElectronico(string nombre, int codigo, double precio, int cantidad, int garantiaMeses)
            : base(nombre, codigo, precio, cantidad)
        {
            GarantiaMeses = garantiaMeses;
        }

        public override double CalcularImpuesto()
        {
            return Precio * 0.18;
        }
    }

    // producto alimento
    public class productoAlimento : productos
    {
        public string FechaVencimiento { get; set; }

        public productoAlimento(string nombre, int codigo, double precio, int cantidad, string fechaVencimiento)
            : base(nombre, codigo, precio, cantidad)
        {
            FechaVencimiento = fechaVencimiento;
        }

        public override double CalcularImpuesto()
        {
            return Precio * 0.08;
        }
    }
}