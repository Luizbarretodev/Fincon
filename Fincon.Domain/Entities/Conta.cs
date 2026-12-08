using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fincon.Domain.Entities;

public class Conta
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public Guid UsuarioId { get; private set; }

    public Conta(string nome, Guid usuarioId)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome é obrigatório", nameof(nome));
        }
        if (usuarioId == Guid.Empty)
        {
            throw new ArgumentException("Usuário não pode ficar vazio", nameof(usuarioId));
        }

        Nome = nome;
        UsuarioId = usuarioId;
        Id = Guid.NewGuid();
    }

    public void AtualizarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome é obrigatório", nameof(nome));
        }
        Nome = nome;
    }
}