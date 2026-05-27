// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite seu nome: ");
string nome = Console.ReadLine();


Console.WriteLine("Digite seu dia de nascimento: ");
int dia = int.Parse(Console.ReadLine());

Console.WriteLine("Digite sua nota bruta: ");
double nota = double.Parse(Console.ReadLine());


double bonus = dia / 10;

double notaFinal = nota + bonus;

if (notaFinal >= 60)
{
    Console.WriteLine($"{nome}, foi aprovado com a nota {notaFinal}");

}
else
{
    Console.WriteLine($"{nome}, esta em recuperação com a nota {notaFinal}");
}
