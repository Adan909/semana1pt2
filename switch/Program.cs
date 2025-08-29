//restaurante
int menu = 2;
string numero;

switch (menu)
{
    case 1:
        numero = "Pizza";
        break;
    case 2:
        numero = "hamburguesa";
        break;
    case 3:
        numero = "spaguetti";
        break;
    default:
        numero = "Numero invalido";
        break;

}
Console.WriteLine(numero);
