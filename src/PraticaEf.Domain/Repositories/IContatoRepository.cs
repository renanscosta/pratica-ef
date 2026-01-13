using System;
using PraticaEf.Domain.Entities;

namespace PraticaEf.Domain.Repositories;

public interface IContatoRepository
{
    void Add(Contato contato);
    Task<Contato> GetByIdAsync(int id);
    Task UpdateAsync(Contato contato);
    Task DeleteAsync(int id);
    Task<IList<Contato>> FindByNameAsync(string nome);
}
