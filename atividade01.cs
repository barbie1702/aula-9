//usa os comandos no terminal
using System;
//organiza o programa 
class Program
{
    //comeca a executar o programa
    static void Main()
    //declaração de variáveis
    {
       
    double Fahrenheit, Celsius, Kelvin;
string op;

Console.WriteLine("adicione uma temperatura: ");
op = Console.ReadLine();
Fahrenheit=double.Parse(Console.ReadLine());
Celsius=double.Parse(Console.ReadLine());
Console.Write( "C = (F-32) x 5/9: ");
Kelvin=double.Parse(Console.ReadLine());
Console.Write("K = C + 273.15: ");

switch (op)
{
    case "C":
        Console.WriteLine($"A temperatura em Celsius: {(Fahrenheit - 32) * 5 / 9}");
        break;
    case "K":
        Console.WriteLine($"A temperatura em Kelvin: {Celsius + 273.15}");
        break;
}