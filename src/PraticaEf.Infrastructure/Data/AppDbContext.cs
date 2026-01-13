using System;
using Microsoft.EntityFrameworkCore;
using PraticaEf.Domain.Entities;

namespace PraticaEf.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Contato> Contatos { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
}
