// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite o seu nome: ");
string nome= Console.ReadLine();


Console.WriteLine("Digite seu número de chamada: ");
int num= int.Parse(Console.ReadLine());

Console.WriteLine("Digite seu ano de nascimento: ");
int ano= int.Parse(Console.ReadLine());

int senhaMestra = num + ano;


Console.WriteLine("Digite sua senha");
int senha = int.Parse(Console.ReadLine());


if( senha == senhaMestra)
{
    Console.WriteLine($"{nome}, desbloqueado com sucesso!");
}
else
{
    Console.WriteLine($"{nome}, acesso negado.");
}