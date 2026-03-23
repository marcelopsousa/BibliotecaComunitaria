using BibliotecaComunitaria.Domain.Exceptions;

namespace BibliotecaComunitaria.Domain.Entities;

public class Livro
{
    public Guid Id { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public int AnoPublicacao { get; private set; }
    public int QuantidadeDisponivel { get; private set; }

    public Livro(Guid id, string titulo, string autor, int anoPublicacao, int quantidadeDisponivel)
    {
        if (id == Guid.Empty)
            throw new DomainException("Id do livro é obrigatório.");

        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("Título é obrigatório.");

        if (string.IsNullOrWhiteSpace(autor))
            throw new DomainException("Autor é obrigatório.");

        if (quantidadeDisponivel < 0)
            throw new DomainException("Quantidade disponível não pode ser negativa.");

        Id = id;
        Titulo = titulo;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
        QuantidadeDisponivel = quantidadeDisponivel;
    }

    public void EmprestarExemplar()
    {
        if (QuantidadeDisponivel <= 0)
            throw new DomainException("Não há exemplares disponíveis para empréstimo.");

        QuantidadeDisponivel--;
    }

    public void DevolverExemplar()
    {
        QuantidadeDisponivel++;
    }
}