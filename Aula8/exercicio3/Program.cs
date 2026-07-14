using System;
 
public struct livro
{
    public string titulo;
    public string autor;
    public int anopublicacao;
    public int numeropaginas;
    public float preco;
    }
    class livro9{
      static void Main() {
     livro[]livros = new livro[3];
     float precototal = 0;
     int paginastotais = 0;
    for (int i = 0; i<livros.Length; i++){

            Console.Write("Título: ");
            livros[i].titulo = Console.ReadLine();

            Console.Write("autor: ");
            livros[i].autor = Console.ReadLine();

            Console.Write("ano de publicação: ");
            livros[i].anopublicacao = int.Parse(Console.ReadLine());

            Console.Write("numero de paginas: ");
            livros[i].numeropaginas = int.Parse(Console.ReadLine());

            Console.Write("Preco: ");
            livros[i].preco = float.Parse(Console.ReadLine());
        }
         for (int i = 0; i<livros.Length; i++){

            Console.WriteLine($"Livro {i + 1}");
            Console.WriteLine($"Título: {livros[i].titulo}");
            Console.WriteLine($"Autor: {livros[i].autor}");
            Console.WriteLine($"Ano de Publicação: {livros[i].anopublicacao}");
            Console.WriteLine($"Número de Páginas: {livros[i].numeropaginas}");
            Console.WriteLine($"Preço: R$ {livros[i].preco}");
            precototal += livros[i].preco;
            paginastotais += livros[i].numeropaginas;
      }
      float mediaPaginas = (float)paginastotais / livros.Length;

        Console.WriteLine($"Preço total dos livros: R$ {precototal}");
        Console.WriteLine($"Média de páginas: {mediaPaginas}");
    }
    }
    
