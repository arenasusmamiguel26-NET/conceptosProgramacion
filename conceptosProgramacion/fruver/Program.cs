// See https://aka.ms/new-console-template for more information
Console.WriteLine("Bienvenidos a Fruver!,seleccione una fruta:");
Console.WriteLine("1. mango");
Console.WriteLine("2. banano");
Console.WriteLine("3. sandia");
Console.WriteLine("4. pera");
Console.WriteLine("5. anon");
do
{
    Console.WriteLine("seleccionar una opcion:");
    var opcion = Console.ReadLine();
    if (int.TryParse(opcion, out int N1))
    {
        Console.WriteLine("opcion valida");
    }
    else
    {
        Console.WriteLine("no es una opcion valida, escriba numeros ombeeee");
    }

    if (opcion == "2")
    {
        Console.WriteLine("elegiste banano");
    }
    else if (opcion == "1")
    {
        Console.WriteLine("elegiste mango");
    }
    else if (opcion == "3")
    {
        Console.WriteLine("elegiste sandia");
    }
    else if (opcion == "4")
    {
        Console.WriteLine("elegiste pera");
    }
    else if (opcion == "5")
    {
        Console.WriteLine("elegiste anon");
    }
    
    } while (true);



