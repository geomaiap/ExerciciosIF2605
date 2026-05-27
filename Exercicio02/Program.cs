// See https://aka.ms/new-console-template for more information
using System.ComponentModel;
double desc;
Console.WriteLine("Digite o nome do cliente: ");
string nome= Console.ReadLine();


Console.WriteLine("Digite o mês de nascimento em formato númerico: ");
int mes = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor total da compra: ");
double valor = double.Parse(Console.ReadLine());    

if(mes <=6)
{
   desc = valor * 0.10;

}
else
{
    desc = valor * 0.05;
}

Console.WriteLine($"{nome}, o valor total a ser pago é de ${desc},00");