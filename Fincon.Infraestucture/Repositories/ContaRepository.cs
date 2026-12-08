using Fincon.Application.Interfaces;
using Fincon.Domain.Entities;
using Fincon.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fincon.Infrastructure.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly AppDbContext _context;

    public ContaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Conta>> ListarAsync()
    {
        return await _context.Contas.ToListAsync();
    }

    public async Task<bool> ExisteAsync(Guid id, Guid usuarioId)
    {
        return await _context.Contas.AnyAsync(c => c.Id == id);
    }
    public async Task CriaContaAsync(Conta conta)
    {
        _context.Add(conta);
        await _context.SaveChangesAsync();
    }

    public async Task<Conta?> ObterPorIdAsync(Guid id, Guid usuarioId)
    {
        return await _context.Contas.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AtualizarAsync(Conta conta, Guid usuarioId)
    {
        _context.Contas.Add(conta);
        await _context.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Guid id, Guid usuarioId)
    {
        var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == id);
        if (conta != null)
        {
            _context.Contas.Remove(conta);
            await _context.SaveChangesAsync();
        }
    }
}