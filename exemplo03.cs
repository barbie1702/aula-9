double a, b;
string op;

Console.WriteLine("Primeiro numero: ");
a = double.Parse(Console.ReadLine());
Console.Write("Operacao (+, -, *, /): ");
op = Console.ReadLine();
Console.WriteLine("Segundo numero: ");
b = double.Parse(Console.ReadLine());

switch (op)
{
    case "+":
        Console.WriteLine($"O resultado: {a + b}");
        break;
    case "-":
        Console.WriteLine($"O resultado: {a - b}");
        break;
    case "*":
        Console.WriteLine($"O resultado: {a * b}");
        break;
    case "/":
        Console.WriteLine($"O resultado: {a / b}");
        break;
        if (b == 0)
        {
            Console.WriteLine("Nao e possivel dividir por zero");
        }
        else
        {
            Console.WriteLine($"O resultado: {a / b}");
        }
        break;
    default:
        Console.WriteLine("Operacao invalida");
        break;
}