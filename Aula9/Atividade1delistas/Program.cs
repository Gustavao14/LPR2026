using System;
using System.Collections.Generic;
class Program
{
 static void Main()
 {
    Dictionary<string, int> boletim = new Dictionary<string, int>();

    for (int i = 0; i <= 4; i++) {

        Console.Write($"Digite o nome do aluno {i}: ");
            string nome = Console.ReadLine();

            int nota;
            while (true)
            { 
                Console.Write($"Digite a nota de {nome}: ");
                if (int.TryParse(Console.ReadLine(), out nota) && nota >= 0 && nota <= 10)
                {
                    continue;
                }
              Console.WriteLine("Nota inválida! Digite um número entre 0 e 10.");
            }
             boletim.Add(nome, nota);
        }
double maiornotas = boletim.Values.Max();
double menornotas = boletim.Values.Min();
double medianotas = boletim.Values.Average();
    foreach (KeyValuePair<string, int> aluno in boletim)
        {
            Console.WriteLine($"Aluno: {aluno.Key}  Nota: {aluno.Value}");
        }

        Console.WriteLine($"Maior nota cadastrada: {maiornotas}");
        Console.WriteLine($"Menor nota cadastrada: {menornotas}");
        Console.WriteLine($"Média geral da turma: {medianotas}");
    }
 }