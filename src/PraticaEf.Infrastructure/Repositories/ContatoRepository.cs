using System;
using Microsoft.EntityFrameworkCore;
using PraticaEf.Domain.Entities;
using PraticaEf.Domain.Repositories;
using PraticaEf.Infrastructure.Data;

namespace PraticaEf.Infrastructure.Repositories;

public class ContatoRepository : IContatoRepository
{
    private readonly AppDbContext _context;

    public ContatoRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Contato contato)
    {
        _context.Contatos.Add(contato);
        _context.SaveChanges();
    }

    public async Task<Contato> GetByIdAsync(int id)
    {
        return await _context.Contatos
        .AsNoTracking()
        .FirstOrDefaultAsync(c => c.Id == id, CancellationToken.None);
    }

    public Task UpdateAsync(Contato contato)
    {
        _context.Contatos.Update(contato);
        return _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var contato = await _context.Contatos.FindAsync(id);
        if (contato != null)
        {
            _context.Contatos.Remove(contato);
            await _context.SaveChangesAsync();
        }
    }
    public async Task<IList<Contato>> FindByNameAsync(string nome)
    {
        return await _context.Contatos
        .AsNoTracking()
        .Where(c => c.Nome.Contains(nome))
        .ToListAsync();
    }
}
