// See https://aka.ms/new-console-template for more information

/* Declare duas variáveis: uma para o nome e outra para o número de chamada.
 * (Dica: string para texto, int para número inteiro).*/

int num;
string nome;

//Peça ao usuário para digitar o seu Nome Completo. (Dica: use Console.ReadLine()).

Console.WriteLine("Digite seu nome completo: ");
nome = Console.ReadLine();

/*Peça ao usuário para digitar o seu Número de Chamada. 
(Dica: lembre-se de converter o texto para inteiro usando int.Parse() ou Convert.ToInt32()).*/

Console.WriteLine("Digite o seu número de chamada: ");
num = int.Parse(Console.ReadLine());


/* Crie uma estrutura condicional para verificar se o número de chamada é par. 
 * (Dica: use o operador de módulo matemático if (numero % 2 == 0)).*/

if(num % 2 == 0)
{
    Console.WriteLine($"{nome}, acesso liberado às Terças e Quintas.");
}
else
{
    Console.WriteLine($"{nome}, acesso liberado às Segundas e Quartas.");
}
