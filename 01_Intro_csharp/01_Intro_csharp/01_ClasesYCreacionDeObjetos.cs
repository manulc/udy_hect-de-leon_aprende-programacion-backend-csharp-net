namespace ClasesYCreacionDeObjetos
{
    partial class Program
    {
        public static void ClasesYCreacionDeObjetos()
        {
            // Primera forma de crear un objeto.
            Sale sale1 = new Sale();
            sale1.TotalPrice = 15;

            // Segunda forma de crear un objeto.
            var sale2 = new Sale(); // Solo se puede usar "var" cuando se declara e inicializa al mismo tiempo una variable.
            sale2.TotalPrice = 10;

            // Tercera forma de crear un objeto.
            Sale sale3 = new();
            sale3.TotalPrice = 5;

            Sale sale4 = new Sale(12);
            Console.WriteLine(sale4.GetInfo());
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

        public string GetInfo()
        {
            PrivateMethod();
            return "Total price is " + TotalPrice;
        }

        private void PrivateMethod()
        {
            Console.WriteLine("This is a private method.");
        }

    }
}
