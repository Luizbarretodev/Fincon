using Fincon.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fincon.Application.Interfaces;

public interface IContaRepository
{
    Task<List<Conta>> ListarAsync();
    Task<bool> ExisteAsync(Guid id, Guid usuarioId);
    Task CriaContaAsync(Conta conta);
    Task<Conta?> ObterPorIdAsync(Guid id, Guid usuarioId);
    Task AtualizarAsync(Conta conta, Guid usuarioId);
    Task ExcluirAsync(Guid id, Guid usuarioId);
}