using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer.Entities;

namespace BibliotecaComunitaria.Infrastructure.Mappers;

public static class EmprestimoMapper
{
    public static Emprestimo ToDomain(EmprestimoEntity entity)
    {
        var emprestimo = new Emprestimo(
            entity.Id,
            entity.LivroId,
            entity.DataEmprestimo);

        if (entity.DataDevolucao.HasValue)
        {
            emprestimo.RegistrarDevolucao(entity.DataDevolucao.Value);
        }

        return emprestimo;
    }

    public static EmprestimoEntity ToEntity(Emprestimo domain)
    {
        return new EmprestimoEntity
        {
            Id = domain.Id,
            LivroId = domain.LivroId,
            DataEmprestimo = domain.DataEmprestimo,
            DataDevolucao = domain.DataDevolucao,
            Status = (int)domain.Status
        };
    }

    public static void UpdateEntity(Emprestimo domain, EmprestimoEntity entity)
    {
        entity.LivroId = domain.LivroId;
        entity.DataEmprestimo = domain.DataEmprestimo;
        entity.DataDevolucao = domain.DataDevolucao;
        entity.Status = (int)domain.Status;
    }
}