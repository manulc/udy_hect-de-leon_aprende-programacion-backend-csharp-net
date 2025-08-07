namespace Herencia
{
    partial class Program
    {
        public static void Herencia()
        {
            SaleWithTax saleWithTax = new(12, 1.16m);
            Console.WriteLine(saleWithTax.GetInfo());

        }
    }
}

class Sale
{
    public decimal TotalPrice { get; set; }
    //public decimal TotalPrice { get; } // Propiedad con solo método getter (solo se puede acceder a ella).
    //public decimal TotalPrice { set; } // Propiedad con solo método setter (solo se puede modificar).

    private string _some; // Propiedad privada (se suele poner un "_" al inicio del nombre de la propiedad privada).
                          // También existe el modificador de acceso "protected" que se utiliza en Herencia.

    public Sale()
    {
        _some = "hello";
    }

    public Sale(decimal totalPrice) : this() // Invoca al constructor por defecto o vacío.
    {
        TotalPrice = totalPrice;
    }

    // Declaramos el método como virtual para poder sobrescribirlo en una clase derivada o hija.
    public virtual string GetInfo()
    {
        PrivateMethod();
        return "Total price is " + TotalPrice;
    }

    private void PrivateMethod()
    {
        Console.WriteLine("This is a private method.");
    }

    protected void ProtectedMethod()
    {
        Console.WriteLine("This is a protected method.");
    }

}

// Herencia.
// En C#, solo se puede heredar de una clase.
class SaleWithTax : Sale
{
    public decimal Tax { get; set; }

    public SaleWithTax(decimal totalPrice, decimal tax) : base(totalPrice) // Llama al constructor de la clase base o padre.
    {
        Tax = tax;
    }

    // Con override indicamos que vamos a sobrescribir el método de la clase base o padre.
    public override string GetInfo()
    {
        ProtectedMethod();
        return "Total price is " + TotalPrice + " with tax " + Tax;
    }

    // Sobrecarga de métodos.
    public string GetInfo(string message)
    {
        return message;
    }

    public string GetInfo(int num)
    {
        return num.ToString();
    }
}
