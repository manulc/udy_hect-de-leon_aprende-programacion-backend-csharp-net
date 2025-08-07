namespace ProgFuncional
{
    partial class Program
    {
        public static void ProgFuncional()
        {
            Console.WriteLine(Subtraction(5, 2));
            Console.WriteLine(GetTomorrow1());

            DateTime date = new DateTime(2023, 10, 01);
            Console.WriteLine(GetTomorrow2(date));

            Beer beer1 = new Beer { Name = "Guinness" };
            BeerNameToUpper1(beer1);
            Console.WriteLine(beer1.Name);

            Beer beer2 = new Beer { Name = "Paulaner" };
            BeerNameToUpper2(beer2);
            Console.WriteLine(beer2.Name);

            // Las funciones se pueden asignar a variables.
            // Action<string> -> Declara una función que tiene un parámetro de entrada de tipo string y no devuelve nada.
            // En general, Action<> siempre declara una función que tiene parámetros de entrada pero nunca devuelve datos.
            Action<string> showMessage1 = ShowMessage1;
            showMessage1("Hello");
            Some1(showMessage1, "Bye");

            // Func<string, string> -> Declara una función que tiene un parámetro de entrada de tipo string y devuelve otro string.
            // En general, Func<> permite declarar funciones que tienen parámetros de entrada y siempre devuelve algún dato.
            Func<string, string> showMessage2 = ShowMessage2;
            Some2(showMessage2, "Bye");
        }

        /* 
           Funciones Puras -> Aquellas que cumplen las 2 siguientes condiciones:
            - Siempre devuelve el mismo valor para los mismos argumentos de entrada.
            - No alteran o modifican elementos externos a la función.
        */

        // Ejemplo de Función Pura.
        static int Subtraction(int num1, int num2)
        {
            return num1 - num2;
        }

        // Ejemplo de una Función Impura o No Pura -> Siempre devuelve un valor distinto cada vez que se invoca.
        static DateTime GetTomorrow1()
        {
            return DateTime.Now.AddDays(1);
        }

        // Ejemplo de Función Pura -> Para una misma fecha, siempre devuelve la misma fecha para el día siguiente.
        // DateTime en C# es un Struct y los Structs se pasan a la funciones por valor y no por referencia, como sí ocurre con los objetos.
        // Por lo tanto, la función sigue siendo una Función Pura porque tampoco modifica elementos externos.
        static DateTime GetTomorrow2(DateTime date)
        {
            return date.AddDays(1);
        }

        // Ejemplo de una Función Impura o No Pura -> Modifica el objeto Beer que se pasa como argumento de entrada a la función.
        static void BeerNameToUpper1(Beer beer)
        {
            beer.Name = beer.Name.ToUpper();
        }

        // Ejemplo de una Función Pura -> En este caso, no se modifica el objeto Beer que se pasa como argumento de entrada a la función.
        static Beer BeerNameToUpper2(Beer beer)
        {
            var newBeer = new Beer { Name = beer.Name.ToUpper() };
            return newBeer;
        }

        static void ShowMessage1(string message)
        {
            Console.WriteLine(message);
        }

        // Se trata de una función de Primer Order -> Aquellas que tienen al menos un parámetro de entrada que es una función o devuelven otra función.
        // Action<string> -> Declara una función que tiene un parámetro de entrada de tipo string y no devuelve nada.
        // En general, Action<> siempre declara una función que tiene parámetros de entrada pero nunca devuelve datos.
        static void Some1(Action<string> fn, string message)
        {
            Console.WriteLine("Hace algo inicio");
            fn(message);
            Console.WriteLine("Hace algo al final");
        }

        static string ShowMessage2(string message)
        {
            return message.ToUpper(); ;
        }

        // Otra función de Primer Order.
        // Func<string, string> -> Declara una función que tiene un parámetro de entrada de tipo string y devuelve otro string.
        // En general, Func<> permite declarar funciones que tienen parámetros de entrada y siempre devuelve algún dato.
        static void Some2(Func<string, string> fn, string message)
        {
            Console.WriteLine("Hace algo inicio");
            Console.WriteLine(fn(message));
            Console.WriteLine("Hace algo al final");
        }
    }

    class Beer
    {
        public string Name { get; set; }
    }
}
