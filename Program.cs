using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("CALCULADORA.");

        Console.Write("Ingrese el primer número: ");
        int num1 = int.Parse(Console.ReadLine());
        Console.Write("Ingrese el segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Seleccione la operación ([+], [-], [*], [/], [%]):");

      
        string respuesta = Console.ReadLine();

        if (respuesta == "+")
        {
            int resultado = num1 + num2;
            Console.WriteLine("El resultado de la suma es: " + resultado);
        }
        else if (respuesta == "-")
        {
            int resultado = num1 - num2;
           
            Console.WriteLine("El resultado de la resta es: " + resultado);
        }
        else if (respuesta == "*")
        {
            Console.WriteLine("Resultado: " + (num1 * num2));
        }
        else if (respuesta == "/")
        {
           
            Console.WriteLine("Resultado: " + (num1 / num2));
        }
        else
        {
            Console.WriteLine("Operación no válida.");
        }
    }
}