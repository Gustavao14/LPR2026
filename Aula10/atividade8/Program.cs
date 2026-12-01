using System;
using System.Collections.Generic;
using System.Linq;

public class Aluno
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string MatriculaCodigo { get; set; }

    private readonly List<Matricula> _matriculas = new();
    public IReadOnlyCollection<Matricula> Matriculas => _matriculas.AsReadOnly();

    public Aluno(int id, string nome, string matriculaCodigo)
    {
        Id = id;
        Nome = nome;
        MatriculaCodigo = matriculaCodigo;
    }

    // f) Verifica se o aluno já possui matrícula na turma informada
    public bool EstaMatriculadoEm(Turma turma)
    {
        if (turma is null)
            throw new ArgumentNullException(nameof(turma));

        return _matriculas.Any(m => m.Turma == turma);
    }

    // d) Adiciona uma nova Matrícula a partir do Aluno
    public Matricula AdicionarMatricula(Turma turma, DateTime? dataMatricula = null)
    {
        if (turma is null)
            throw new ArgumentNullException(nameof(turma));

        if (EstaMatriculadoEm(turma))
            throw new InvalidOperationException(
                $"O aluno '{Nome}' já está matriculado na turma '{turma.Nome}'."
            );

        var matricula = new Matricula(this, turma, dataMatricula ?? DateTime.Now);
        RegistrarMatriculaInterna(matricula);
        turma.RegistrarMatriculaInterna(matricula);

        return matricula;
    }

    internal void RegistrarMatriculaInterna(Matricula matricula)
    {
        if (!_matriculas.Contains(matricula))
        {
            _matriculas.Add(matricula);
        }
    }

    public override string ToString() => $"{Nome} ({MatriculaCodigo})";
}

public class Turma
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Codigo { get; set; }

    private readonly List<Matricula> _matriculas = new();
    public IReadOnlyCollection<Matricula> Matriculas => _matriculas.AsReadOnly();

    public Turma(int id, string nome, string codigo)
    {
        Id = id;
        Nome = nome;
        Codigo = codigo;
    }

    // f) Verifica se o aluno já está matriculado nesta turma
    public bool PossuiAluno(Aluno aluno)
    {
        if (aluno is null)
            throw new ArgumentNullException(nameof(aluno));

        return _matriculas.Any(m => m.Aluno == aluno);
    }

    // d) Adiciona uma nova Matrícula a partir da Turma
    public Matricula AdicionarMatricula(Aluno aluno, DateTime? dataMatricula = null)
    {
        if (aluno is null)
            throw new ArgumentNullException(nameof(aluno));

        if (PossuiAluno(aluno) || aluno.EstaMatriculadoEm(this))
            throw new InvalidOperationException(
                $"O aluno '{aluno.Nome}' já está matriculado na turma '{Nome}'."
            );

        var matricula = new Matricula(aluno, this, dataMatricula ?? DateTime.Now);
        RegistrarMatriculaInterna(matricula);
        aluno.RegistrarMatriculaInterna(matricula);

        return matricula;
    }

    // g) Retorna a lista de todos os alunos matriculados na turma
    public List<Aluno> ObterAlunosMatriculados()
    {
        return _matriculas
            .Select(m => m.Aluno)
            .Distinct()
            .ToList();
    }

    internal void RegistrarMatriculaInterna(Matricula matricula)
    {
        if (!_matriculas.Contains(matricula))
        {
            _matriculas.Add(matricula);
        }
    }

    public override string ToString() => $"{Nome} [{Codigo}]";
}

public class Matricula
{
    public int Id { get; set; }
    public Aluno Aluno { get; private set; }
    public Turma Turma { get; private set; }

    // e) Atributo para registrar a data da matrícula
    public DateTime DataMatricula { get; set; }

    private static int _contadorId = 1;

    public Matricula(Aluno aluno, Turma turma, DateTime dataMatricula)
    {
        Id = _contadorId++;
        Aluno = aluno ?? throw new ArgumentNullException(nameof(aluno));
        Turma = turma ?? throw new ArgumentNullException(nameof(turma));
        DataMatricula = dataMatricula;
    }

    public override string ToString()
    {
        return $"Matrícula #{Id}: {Aluno.Nome} -> {Turma.Nome} em {DataMatricula:dd/MM/yyyy}";
    }
}

public class Program
{
    public static void Main()
    {
        var aluno1 = new Aluno(1, "Lucas Ferreira", "ALU-2026-01");
        var aluno2 = new Aluno(2, "Mariana Costa", "ALU-2026-02");

        var turmaCSharp = new Turma(10, "Programação C#", "CS-101");
        var turmaBancoDados = new Turma(20, "Banco de Dados", "BD-102");

        // d) Adicionando matrículas tanto via Aluno quanto via Turma
        aluno1.AdicionarMatricula(turmaCSharp, new DateTime(2026, 2, 10));
        aluno1.AdicionarMatricula(turmaBancoDados, new DateTime(2026, 2, 12));
        turmaCSharp.AdicionarMatricula(aluno2, new DateTime(2026, 2, 15));

        // f) Testando prevenção de matrícula duplicada
        try
        {
            turmaCSharp.AdicionarMatricula(aluno1);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Bloqueio de duplicidade: {ex.Message}\n");
        }

        // g) Listando alunos matriculados em cada turma
        Console.WriteLine($"Alunos em {turmaCSharp}:");
        foreach (var aluno in turmaCSharp.ObterAlunosMatriculados())
        {
            Console.WriteLine($" - {aluno}");
        }

        Console.WriteLine($"\nAlunos em {turmaBancoDados}:");
        foreach (var aluno in turmaBancoDados.ObterAlunosMatriculados())
        {
            Console.WriteLine($" - {aluno}");
        }

        // Consultando matrículas a partir do aluno
        Console.WriteLine($"\nMatrículas de {aluno1.Nome}:");
        foreach (var m in aluno1.Matriculas)
        {
            Console.WriteLine($" - {m}");
        }
    }
}