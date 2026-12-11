// Declara as variaveis e mostra a biblioteca
using System.Numerics;
 
double a, b, c, delta;
Complex raizDelta, x1, x2;
// mostre as variaveis e a biblioteca
Console.WriteLine("Digite as constantes a, b e c, " +
    "separadas pela tecla ENTER: ");
a = double.Parse(Console.ReadLine());
// verifica se é diferente de 0
if (a == 0)
{
    Console.WriteLine("Uma equacao quadratica " +
        "necessita que o valor de a " +
        "seja diferente de 0");
    return;
}
// lê os valores de b e c
b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());
 // calcula o delta
delta = (b * b) - 4 * a * c;
 
// Uma conta so, para qualquer delta
raizDelta = Complex.Sqrt(delta);
x1 = (-b + raizDelta) / (2 * a);
x2 = (-b - raizDelta) / (2 * a);
 // mostra o resultado, das variaveis de x1 e x2 real
if (delta >= 0)
{
    Console.WriteLine($"As raizes para {a}, {b} e {c} " +
        $"sao {x1.Real} e {x2.Real}.");
}
//mostre o resultados das raizes complexas, com o x1 e x2 real e imaginario
else
{
    Console.WriteLine("Voce tem duas raizes complexas");
 
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i");
}
 