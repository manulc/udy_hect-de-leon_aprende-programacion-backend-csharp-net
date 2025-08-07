namespace Linq
{
    partial class Program
    {
        // LINQ -> Parecido a lo Streams de Java.
        public static void Linq()
        {
            List<string> names = ["Héctor", "John", "Ana", "Hugo", "María"]; // Otra forma de declarar e inicializar una lista.

            // LINQ usando consultas.
            IEnumerable<string> orderedNames = from name in names // o "var orderedNames = ...;"
                                               //orderby name // Por defecto, de forma ascendente.
                                               orderby name descending // En orden descendente.
                                               select name;

            foreach (string name in orderedNames) // o "foreach (var name in orderedNames)"
                Console.WriteLine(name);

            Console.WriteLine("----------");

            var filteredNames1 = from name in names
                                 where name.Length > 3 && name.Length < 5
                                 select name;

            foreach (var name in filteredNames1) // o "foreach (string name in filteredNames1)"
                Console.WriteLine(name);

            Console.WriteLine("----------");

            // LINQ usando métodos.
            var filteredNames2 = names.Where(name => name.Length > 3 && name.Length < 5)
                                      .OrderByDescending(name => name)
                                      .Select(name => name);

            foreach (var name in filteredNames2) // o "foreach (string name in filteredNames2)"
                Console.WriteLine(name);
        }

    }
}
