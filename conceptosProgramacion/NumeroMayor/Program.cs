
using System.ComponentModel.Design;

    
        do
        {
            Console.Write("Escriba primer número: ");
            string Numero1 = Console.ReadLine();
            if (int.TryParse(Numero1, out int n1))
            {
                // Número válido
            }
           
            else
            {
                Console.WriteLine("Número no válido. Debe ingresar un número entero.-_-");
                continue;
            }

            Console.Write("Escriba segundo número: ");
            string Numero2 = Console.ReadLine();
            if (int.TryParse(Numero2, out int n2))
            {
                // Número válido
            }
            else
            {
                Console.WriteLine("Número no válido. Debe ingresar un número entero.");
                continue;
            }

            Console.Write("Escriba tercer número: ");
            string Numero3 = Console.ReadLine();
            if (int.TryParse(Numero3, out int n3))
            {
                // Número válido
            }
            else
            {
                Console.WriteLine("Número no válido. Debe ingresar un número entero.");
                continue;
            }
            if (n1 == n2)
            {
             Console.WriteLine($"El primer numero y el segundo numero estan repetidos, vuelva a ingresar.");
            continue;
            } 
            if( n1 == n3)
            {
                  Console.WriteLine($"El primer numero y el tercer numero estan repetidos, vuelva a ingresar.");
                continue;
            }
               
            if (n2 == n3 || n2 == n1)
            {
                Console.WriteLine($"El segundo numero y el tercer numero estan repetidos, vuelva a ingresar.");
                continue;
            }
             if (n2 == n1)
         {        Console.WriteLine($"El segundo numero y el primer numero estan repetidos, vuelva a ingresar.");
                continue;
            }
            if (n1 >= n2 && n1 >= n3)
            {
                Console.WriteLine($"El número {n1} es el mayor.");
            }
            else if (n2 >= n1 && n2 >= n3)
            {
                Console.WriteLine($"El número {n2} es el mayor.");
            }
            else
            {
                Console.WriteLine($"El número {n3} es el mayor."); 
            }

        } while (true);
    

