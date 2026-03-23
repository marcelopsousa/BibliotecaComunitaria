using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Domain.Enums;
using BibliotecaComunitaria.Domain.Exceptions;
using FluentAssertions;

namespace BibliotecaComunitaria.Domain.Tests.Entities;

public class EmprestimoTests
{
    [Fact]
    public void Deve_Criar_Emprestimo_Valido()
    {
        var livroId = Guid.NewGuid();
        var dataEmprestimo = DateTime.UtcNow;

        var emprestimo = new Emprestimo(
            Guid.NewGuid(),
            livroId,
            dataEmprestimo);

        emprestimo.LivroId.Should().Be(livroId);
        emprestimo.DataEmprestimo.Should().Be(dataEmprestimo);
        emprestimo.Status.Should().Be(StatusEmprestimo.Ativo);
        emprestimo.DataDevolucao.Should().BeNull();
    }

    [Fact]
    public void Nao_Deve_Criar_Emprestimo_Sem_LivroId()
    {
        var act = () => new Emprestimo(
            Guid.NewGuid(),
            Guid.Empty,
            DateTime.UtcNow);

        act.Should().Throw<DomainException>()
            .WithMessage("LivroId é obrigatório.");
    }

    [Fact]
    public void Deve_Registrar_Devolucao()
    {
        var emprestimo = new Emprestimo(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow);

        var dataDevolucao = DateTime.UtcNow;

        emprestimo.RegistrarDevolucao(dataDevolucao);

        emprestimo.Status.Should().Be(StatusEmprestimo.Devolvido);
        emprestimo.DataDevolucao.Should().Be(dataDevolucao);
    }

    [Fact]
    public void Nao_Deve_Permitir_Devolver_Duas_Vezes()
    {
        var emprestimo = new Emprestimo(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow);

        emprestimo.RegistrarDevolucao(DateTime.UtcNow);

        var act = () => emprestimo.RegistrarDevolucao(DateTime.UtcNow.AddMinutes(5));

        act.Should().Throw<DomainException>()
            .WithMessage("Este empréstimo já foi devolvido.");
    }
}