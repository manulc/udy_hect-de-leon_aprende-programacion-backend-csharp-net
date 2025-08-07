using System.Text.Json;

namespace SerializacionDeserializacionJSON
{
    partial class Program
    {
        public static void SerializacionDeserializacionJSON()
        {
            // Crea una instancia u objeto de la clase Person y seguidamente invoca los métodos setter de sus propiedades (el orden no importa).
            var bob = new Person() { Age = 36, Name = "Bob" };

            // Serialización.
            string bobJson = JsonSerializer.Serialize(bob);
            Console.WriteLine(bobJson);

            // @"" -> Permite poner texto en varias líneas respetando el formato.
            string myJson = @"
                {
                    ""Name"":""John"",
                    ""Age"":55
                }
            ";

            // Deserialización.
            Person john = JsonSerializer.Deserialize<Person>(myJson)!;
            Console.WriteLine($"{john.Name}, {john.Age} años");
        }
    }

    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        // Cuando un método (o una función) solo tiene una sentencia en su cuerpo, podemos implementarlo de esta forma usando "=>":
        public static string Get() => "Hola";
        /*public static string Get()
        {
            return "Hola";
        }*/
    }
}
