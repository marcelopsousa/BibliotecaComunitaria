using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Domain.Exceptions;
using FluentAssertions;

namespace BibliotecaComunitaria.Domain.Tests.Entities;

public class LivroTests
{
    [Fact]
    public void Deve_Criar_Livro_Valido()
    {
        var act = () => new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            3);

        act.Should().NotThrow();
    }

    [Fact]
    public void Nao_Deve_Criar_Livro_Sem_Titulo()
    {
        var act = () => new Livro(
            Guid.NewGuid(),
            "",
            "Monteiro Lobato",
            1936,
            3);

        act.Should().Throw<DomainException>()
            .WithMessage("Título é obrigatório.");
    }

    [Fact]
    public void Nao_Deve_Criar_Livro_Sem_Autor()
    {
        var act = () => new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "",
            1936,
            3);

        act.Should().Throw<DomainException>()
            .WithMessage("Autor é obrigatório.");
    }

    [Fact]
    public void Nao_Deve_Criar_Livro_Com_Quantidade_Negativa()
    {
        var act = () => new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            -1);

        act.Should().Throw<DomainException>()
            .WithMessage("Quantidade disponível não pode ser negativa.");
    }

    [Fact]
    public void Deve_Reduzir_Quantidade_Ao_Emprestar()
    {
        var livro = new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            3);

        livro.EmprestarExemplar();

        livro.QuantidadeDisponivel.Should().Be(2);
    }

    [Fact]
    public void Nao_Deve_Permitir_Emprestimo_Sem_Estoque()
    {
        var livro = new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            0);

        var act = () => livro.EmprestarExemplar();

        act.Should().Throw<DomainException>()
            .WithMessage("Não há exemplares disponíveis para empréstimo.");
    }

    [Fact]
    public void Deve_Aumentar_Quantidade_Ao_Devolver()
    {
        var livro = new Livro(
            Guid.NewGuid(),
            "Sítio do Pica Pau Amarelo",
            "Monteiro Lobato",
            1936,
            1);

        livro.DevolverExemplar();

        livro.QuantidadeDisponivel.Should().Be(2);
    }
}