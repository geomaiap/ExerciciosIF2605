// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite o seu nome: ");
string nome = Console.ReadLine();


Console.WriteLine("Digite o dia do seu nascimento: ");
int dia = int.Parse(Console.ReadLine());

Console.WriteLine("Digite seu mês de nascimento: ");
int mes = int.Parse(Console.ReadLine());

int secreto = dia * mes;

Console.WriteLine("Digit um palpite de qual é o seu número da sorte.");
int palpite = int.Parse(Console.ReadLine());

if(palpite == secreto)
{
    Console.WriteLine($"{nome}, incrível, você acertou!");
}
else
{
    Console.WriteLine($"Que pena, {nome}, o seu número da sorte era {secreto}.");
}