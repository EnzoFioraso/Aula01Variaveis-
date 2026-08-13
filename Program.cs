//ALT + SHIFT + F para identação ou organização
using System;
using System.Diagnostics;
using System.Globalization;
namespace Aula01Variaveis //tem que ter o mesmo nome do projeto 
{
    public class Program //classe
    {
        static void Main(string[] args)//definindo qual é o meu bloco de codigo principal (nesse caso o string, pq o codigo é string )
        {
Console.WriteLine("Observe o menu abaixo e digite o número referente a opção desejada: ");
Console.WriteLine("1 - Concatenar Palavras");
Console.WriteLine("2 - Verificar Dia da Semana");
Console.WriteLine("3 - Calcular Média");
Console.WriteLine("4 - Calcular Tabuada");

int opcaoEscolhida = int.Parse(Console.ReadLine());

switch (opcaoEscolhida)
{
    case 1:
        ConcatenarPalavras();
        break;
    case 2:
        VerificarAulaEtec();
        break;
    case 3:
        CalcularMedia();
        break;
    case 4:
       CalcularTabuada();
        break;
    default:
        Console.WriteLine("Opção Inválida");
        break;


}

            VerificarAulaEtec();
            CalcularTabuada();
           CalcularMedia();//se eu quiser testar um o ideal é colocar as barras como se eu fosse fazer um comentario
            ConcatenarPalavras();//isso serve pra esse "main" ser identificado//
        }


        






        

public static void VerificarAulaEtec()
        {
            Console.WriteLine("Digite a data");
            DateTime data = DateTime.Parse(Console.ReadLine());

            if(data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday)
            {
                Console.WriteLine("Final de semana! Hoje eu revisarei o conteudo! ");
            }
            else
            {
                Console.WriteLine("Dia de semana! Bora pra Etec");
            }










        }
        public static void CalcularTabuada()
        {
            Console.WriteLine("Digite a tabuada que deseja calcular");
            int tabuada = int.Parse(Console.ReadLine());
            int contador = 0;
            while (contador <= 10)
            {
                string mensagem = string.Format("{0} X {1} = {2} ",  tabuada, contador, tabuada * contador);//defini as posicoes das contas resultados e no final fiz a conta direto
                Console.WriteLine(mensagem);
                contador++;
            }//WHILE basico, to fazendo um contador da tabuada

   }
        public static void CalcularMedia()
        {
            Console.WriteLine("Digite a primeira nota");
            decimal nota1 = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Digite a segunda nota ");
            decimal nota2 = decimal.Parse(Console.ReadLine());

            decimal media = (nota1 + nota2) / 2;
            Console.WriteLine($"A media é {media}");

            if (media >= 7)//o if vem sem chaves quando tem apenas uma linha 
                Console.WriteLine("Aprovado");
            else if (media < 7 && media >= 4)
                Console.WriteLine("Recuperação");
            else
                Console.WriteLine("Reprovado");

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