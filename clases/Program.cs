int clases;
Console.WriteLine("Dime el numero de tu clase: ");
clases = int.Parse(Console.ReadLine());
switch (clases)
{
    case 1:
        Console.WriteLine("Bienvenido a POO");
        break;
    case 2:
        Console.WriteLine("Bienvenido a Software");
        break;
    case 3:
        Console.WriteLine("Bienvenido a robotica");
        break;
    default:
        Console.WriteLine("Invalido");
        break;

}
