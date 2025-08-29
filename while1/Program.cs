
int num, suma = 0;
string entrada;
Console.WriteLine("Dime un numero");
entrada = Console.ReadLine();
num = Convert.ToInt32(entrada);

while (num >= 0)
{
    suma += num;
    Console.WriteLine("Dime un numero");
    entrada = Console.ReadLine();
    num = Convert.ToInt32(entrada);
}
Console.WriteLine("La suma es "+ suma);