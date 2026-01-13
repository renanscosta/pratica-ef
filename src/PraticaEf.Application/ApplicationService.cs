using System;
using PraticaEf.Domain.Entities;
using PraticaEf.Domain.Repositories;

namespace PraticaEf.Application;

public class ApplicationService
{
    private readonly IContatoRepository _contatoRepository;

    public ApplicationService(IContatoRepository contatoRepository)
    {
        _contatoRepository = contatoRepository;
    }

    public async Task AdicionarContato(string nome, string email)
    {
        var contato = new Contato(nome, email);
        _contatoRepository.Add(contato);

    }

    public async Task<Contato> ConsultarContato(int id)
    {
        return await _contatoRepository.GetByIdAsync(id);
    }

    public async Task AtualizarContatoEmail(int id, string novoEmail)
    {
        var contato = await _contatoRepository.GetByIdAsync(id);
        if (contato != null)
        {
            contato.AtualizarEmail(novoEmail);
            await _contatoRepository.UpdateAsync(contato);
        }
    }

    public async Task DeletarContato(int id)
    {
        await _contatoRepository.DeleteAsync(id);
    }

    public async Task BuscarContatosPorNome(string nome)
    {
        var contatos = await _contatoRepository.FindByNameAsync(nome);
        foreach (var contato in contatos)
        {
            Console.WriteLine("Contato encontrado: {0}, {1}", contato.Nome, contato.Email);
        }
    }
}