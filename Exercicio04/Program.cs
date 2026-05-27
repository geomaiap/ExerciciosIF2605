// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite o nome do cliente: ");
string nome = Console.ReadLine();


Console.WriteLine("Digite o número de chamada: ");
int num = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o custo total das peças: ");
double valor = double.Parse(Console.ReadLine());

double limite = 1500 + (num * 15);


if(valor <= limite)
{
    Console.WriteLine($"{nome}, o seu limite é {limite}");
}
else
{
    Console.WriteLine($"{nome}, você excedeu o limite");
}