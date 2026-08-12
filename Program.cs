//ALT + SHIFT + F para identação ou organização
using System;
namespace Aula01Variaveis //tem que ter o mesmo nome do projeto 
{
    public class Program //classe
    {
        static void Main(string[] args)//definindo qual é o meu bloco de codigo principal (nesse caso o string, pq o codigo é string )
        {
            ConcatenarPalavras();//isso serve pra esse "main" ser identificado
        }



        public static void ConcatenarPalavras()
        {

            Console.WriteLine("Digite seu nome: ");
            string nome = Console.ReadLine();//definindo e escaneando a minha variavel

            string frase1 = $"Olá {nome}, hoje é {DateTime.Now}";
            Console.WriteLine(frase1);//falando pro pc mostrar a frase 1, que foi definida acima 

            Console.WriteLine("===========================");

            Console.WriteLine("Quanto custa um dólar em reais?");
            decimal ValorDolarReais = decimal.Parse(Console.ReadLine());
            string frase2 = string.Format("Hoje é {0:dd/MM/yyyy}, o dólar está custando {1:c2}", DateTime.Now, ValorDolarReais);
            Console.WriteLine(frase2);

            Console.WriteLine("===========================");

            string cabecalho = string.Format("{0:dddd}, {0:dd} de {0:MMMM} de {0:yy} - {0:HH:mm:ss}", DateTime.Now);
            Console.WriteLine(cabecalho);
        }


    }
}
//CTRL + " vai colocar direto no terminal 