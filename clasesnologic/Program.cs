Console.WriteLine("Insterta un numero del 1 al 3: ");
string opcion = Console.ReadLine();

switch (opcion)
{
    case "1":
        Console.WriteLine("Tu carrera es medicina");
        break;
    case "2":
        Console.WriteLine("Tu carrera es sistemas");
        break;
    case "3":
        Console.WriteLine("Decidiste ser emprendedor");
        break;
    default:
        Console.WriteLine("Invalido");
        break;   
}