using System;
using System.Collections.Generic;

public class Livro
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int AnoPublicacao { get; set; }

    public Livro(string titulo, string autor, int anoPublicacao)
    {
        Titulo = titulo;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
    }

    public override string ToString()
    {
        return $"\"{Titulo}\" - {Autor} ({AnoPublicacao})";
    }
}

public class Biblioteca
{
    private readonly List<Livro> _livros;

    public IReadOnlyList<Livro> Livros => _livros.AsReadOnly();

    public Biblioteca()
    {
        _livros = new List<Livro>();
    }

    public void AdicionarLivro(Livro livro)
    {
        if (livro is null)
            throw new ArgumentNullException(nameof(livro), "O livro não pode ser nulo.");

        _livros.Add(livro);
    }

    public void ListarLivros()
    {
        Console.WriteLine("=== Catálogo da Biblioteca ===");

        if (_livros.Count == 0)
        {
            Console.WriteLine("Nenhum livro cadastrado.");
            return;
        }

        for (int i = 0; i < _livros.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_livros[i]}");
        }
    }
}

public class Program
{
    public static void Main()
    {
        var biblioteca = new Biblioteca();

        var livro1 = new Livro("Dom Casmurro", "Machado de Assis", 1899);
        var livro2 = new Livro("Clean Code", "Robert C. Martin", 2008);
        var livro3 = new Livro("O Hobbit", "J. R. R. Tolkien", 1937);

        biblioteca.AdicionarLivro(livro1);
        biblioteca.AdicionarLivro(livro2);
        biblioteca.AdicionarLivro(livro3);


        livro2.AnoPublicacao = 2008;

        biblioteca.ListarLivros();
    }
}