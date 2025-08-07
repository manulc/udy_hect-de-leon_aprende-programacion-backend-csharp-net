namespace Lambdas
{
    partial class Program
    {
        public static void Lambdas()
        {
            // Func<int, int, int> -> Declara una función que tiene 2 parámetros de entrada de tipo int y devuelve un dato de tipo int.
            Func<int, int, int> subtraction1 = (int num1, int num2) => num1 - num2;
            Console.WriteLine(subtraction1(5, 2));

            // Forma resumida de la expresión anterior.
            Func<int, int, int> subtraction2 = (num1, num2) => num1 - num2;
            Console.WriteLine(subtraction2(33, 15));

            // Func < int, int> -> Declara una función que tiene 1 parámetro de entrada de tipo int y devuelve un dato de tipo int.
            Func<int, int> multiplyBy2 = num => num * 2;
            Console.WriteLine(multiplyBy2(5));

            // Usamos paréntesis cuando el cuerpo de la función lambda está formada por más de una sentencia.
            Func<int, int> func1 = x =>
            {
                x += 1;
                return x * 5;
            };
            Console.WriteLine(func1(22));

            Some((a, b) => a + b, 5);
        }

        // Función de Orden Superior -> Aquella que tiene al menos una función como parámetro de entrada o que devuelve otra función.
        static void Some(Func<int, int, int> fn, int number)
        {
            Console.WriteLine(fn(number, number));
        }
    }
}
