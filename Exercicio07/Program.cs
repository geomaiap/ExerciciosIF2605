// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite seu nome: ");
string nome = Console.ReadLine();


Console.WriteLine("Digite seu ano de nascimento: ");
int ano = int.Parse(Console.ReadLine());


int idade = 2026 - ano;

if(idade >= 18)
{
    Console.WriteLine($"{nome}, você tem {idade} anos e já pode assinar o contrato.");
}
else
{
    Console.WriteLine($"{nome}, você tem {idade} anos e precisa da assinatura de um responsável.");
}