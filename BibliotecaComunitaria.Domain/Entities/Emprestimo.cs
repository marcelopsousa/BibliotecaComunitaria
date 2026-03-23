using BibliotecaComunitaria.Domain.Enums;
using BibliotecaComunitaria.Domain.Exceptions;

namespace BibliotecaComunitaria.Domain.Entities;

public class Emprestimo
{
    public Guid Id { get; private set; }
    public Guid LivroId { get; private set; }
    public DateTime DataEmprestimo { get; private set; }
    public DateTime? DataDevolucao { get; private set; }
    public StatusEmprestimo Status { get; private set; }

    public Emprestimo(Guid id, Guid livroId, DateTime dataEmprestimo)
    {
        if (id == Guid.Empty)
            throw new DomainException("Id do empréstimo é obrigatório.");

        if (livroId == Guid.Empty)
            throw new DomainException("LivroId é obrigatório.");

        Id = id;
        LivroId = livroId;
        DataEmprestimo = dataEmprestimo;
        Status = StatusEmprestimo.Ativo;
    }

    public void RegistrarDevolucao(DateTime dataDevolucao)
    {
        if (Status == StatusEmprestimo.Devolvido)
            throw new DomainException("Este empréstimo já foi devolvido.");

        DataDevolucao = dataDevolucao;
        Status = StatusEmprestimo.Devolvido;
    }
}