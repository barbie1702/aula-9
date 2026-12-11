int dia;
Console.WriteLine("Digite um numero de (1 a 7):");
dia = int.Parse(Console.ReadLine());
switch (dia)
{
    case 1:
        Console.WriteLine("Domingo");
        break;
    case 2:
        Console.WriteLine("Segunda-feira");
        break;
    case 3:
        Console.WriteLine("Terca-feira");
        break;
    case 4:
        Console.WriteLine("Quarta-feira");
        break;
    case 5:
        Console.WriteLine("Quinta-feira");
        break;
    case 6:
        Console.WriteLine("Sexta-feira");
        break;
    case 7:
        Console.WriteLine("Sabado");
        break;
    default:
        Console.WriteLine("dia invalido");
        break;
}
