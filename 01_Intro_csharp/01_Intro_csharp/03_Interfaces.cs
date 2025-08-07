namespace Interfaces
{
    partial class Program
    {
        public static void Interfaces()
        {
            var sale = new Sale();
            var beer = new Beer();

            Some(sale);
            Some(beer);
        }

        static void Some(ISave iSave)
        {
            iSave.Save();
        }

    }

    interface ISale
    {
        decimal totalPrice { get; set; }
    }

    interface ISave
    {
        void Save();
    }

    // Implementación de una interfaz.
    // La implementación de una interfaz obliga a la clase que la implementa a cumplir las reglas de esa interfaz (es como un contrato a cumplir).
    // En C#, una clase solo puede heredar de otra pero puede implementar más de una interfaz.
    class Sale : ISale, ISave
    {
        public decimal totalPrice { get; set; }

        public void Save()
        {
            Console.WriteLine("Save in DB");
        }
    }

    class Beer : ISave
    {
        public void Save()
        {
            Console.WriteLine("Save in memory.");
        }
    }

}
