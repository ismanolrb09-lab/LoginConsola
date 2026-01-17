using System;

namespace LoginConsola
{

    class program
    {

        static void Main(string[] ars)
        {
            Console.WriteLine("SISTEMA LOGIN");
            Console.WriteLine("Ingrese su usuario ");

            string usuario = Console.ReadLine();
            Console.WriteLine("Ingrese su contraseña");
                int password = int.Parse(Console.ReadLine());

            if ((usuario == "jperez") && (password == 123456))
            {
                Console.WriteLine("Bienvenido al sistema");
            }
            else Console.WriteLine("Error de acceso");
        }
    }
}
  