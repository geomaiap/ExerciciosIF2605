// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite seu nome: ");
string nome = Console.ReadLine();


Console.WriteLine("Digite seu ano de nascimento: ");
int ano = int.Parse(Console.ReadLine());

Console.WriteLine("Digite a temperatura atual: ");
double temp= double.Parse(Console.ReadLine());

int idade = 2026 - ano;

int limite = 80 - idade;

if(temp > limite)
{
    Console.WriteLine($"ALERTA: {nome}, desligue sua maquina!");
}
else
{
    Console.WriteLine("O sistema esta operando em temperatura segura!");
}