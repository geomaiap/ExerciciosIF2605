// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite seu nome: ");
string nome = Console.ReadLine();


Console.WriteLine("Digite o número de chamada: ");
int num = int.Parse(Console.ReadLine());

Console.WriteLine("Digite a quantidade vendida no mês: ");
int venda = int.Parse(Console.ReadLine());

int meta = 30 + num;

if(venda >= meta)
{
    Console.WriteLine($"{nome}, você atingiu a meta, parabéns!");
}
else
{
    int falta = meta - venda;
    Console.WriteLine($"{nome}, faltaramm {falta} vendas para atingir a meta.");
}
