using System;
using System.Collections.Generic;
using System.Linq;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }

    // Lista privada para encapsular e proteger a coleção de reservas
    private readonly List<Reserva> _reservas = new();

    // Exposição somente leitura para evitar alterações externas diretas
    public IReadOnlyCollection<Reserva> Reservas => _reservas.AsReadOnly();

    public Cliente(int id, string nome, string email)
    {
        Id = id;
        Nome = nome;
        Email = email;
    }

    // c) Método para adicionar uma Reserva à lista de reservas do cliente
    public void AdicionarReserva(Reserva reserva)
    {
        if (reserva is null)
            throw new ArgumentNullException(nameof(reserva), "A reserva não pode ser nula.");

        // b) Garante que cada reserva pertença a apenas um cliente
        if (reserva.Cliente != null && reserva.Cliente != this)
            throw new InvalidOperationException("Esta reserva já pertence a outro cliente.");

        if (!_reservas.Contains(reserva))
        {
            _reservas.Add(reserva);
        }

        // d) Mantém a referência do cliente na reserva sincronizada
        if (reserva.Cliente != this)
        {
            reserva.DefinirCliente(this);
        }
    }

    // e) Método que lista/exibe todas as reservas existentes para este cliente
    public void ListarReservas()
    {
        Console.WriteLine($"=== Reservas do Cliente: {Nome} (ID: {Id}) ===");

        if (_reservas.Count == 0)
        {
            Console.WriteLine("Nenhuma reserva encontrada.");
            return;
        }

        foreach (var reserva in _reservas)
        {
            Console.WriteLine(
                $"Reserva #{reserva.Id} | Data: {reserva.DataReserva:dd/MM/yyyy} | Descrição: {reserva.Descricao}"
            );
        }
    }
}

public class Reserva
{
    public int Id { get; set; }
    public DateTime DataReserva { get; set; }
    public string Descricao { get; set; }

    // d) Atributo/propriedade referenciando o cliente que fez a reserva
    public Cliente? Cliente { get; private set; }

    public Reserva(int id, DateTime dataReserva, string descricao, Cliente? cliente = null)
    {
        Id = id;
        DataReserva = dataReserva;
        Descricao = descricao;

        if (cliente != null)
        {
            cliente.AdicionarReserva(this);
        }
    }

    // Método interno para vincular o cliente sem causar recursão infinita
    internal void DefinirCliente(Cliente cliente)
    {
        Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
    }
}

public class Program
{
    public static void Main()
    {
        var cliente1 = new Cliente(1, "Ana Silva", "ana.silva@email.com");
        var cliente2 = new Cliente(2, "Carlos Souza", "carlos.souza@email.com");

        var reserva1 = new Reserva(101, new DateTime(2026, 12, 10), "Quarto Duplo - 3 diárias");
        var reserva2 = new Reserva(102, new DateTime(2026, 12, 20), "Mesa para 4 pessoas - 20h");

        cliente1.AdicionarReserva(reserva1);
        cliente1.AdicionarReserva(reserva2);


        var reserva3 = new Reserva(103, new DateTime(2027, 1, 5), "Pacote Fim de Semana", cliente2);

    
        cliente1.ListarReservas();
        Console.WriteLine();
        cliente2.ListarReservas();

        Console.WriteLine($"A reserva #{reserva1.Id} pertence a: {reserva1.Cliente?.Nome}");
    }
}