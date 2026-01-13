using System;

namespace PraticaEf.Domain.Entities;

public class Contato
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public bool Ativo { get; private set; }

    public Contato(string nome, string email, bool ativo = true)
    {
        Nome = nome;
        Email = email;
        Ativo = ativo;
    }

    public void AtualizarEmail(string novoEmail)
    {
        if (string.IsNullOrWhiteSpace(novoEmail))
            throw new ArgumentException("O email não pode ser vazio.", nameof(novoEmail));

        Email = novoEmail;
    }
}
