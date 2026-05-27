// See https://aka.ms/new-console-template for more information
using System;

Console.WriteLine("Digite seu nome completo: ");
string nome = Console.ReadLine();

Console.WriteLine("Digite o seu número de chamada: ");
int num = int.Parse(Console.ReadLine());


if(num < 15)
{
    Console.WriteLine($"{nome}, seu projeto será focado em Desenvolvimento Web.");
}
else
{
    Console.WriteLine($"{nome}, seu projeto será focado em Banco de Dados.");
}
