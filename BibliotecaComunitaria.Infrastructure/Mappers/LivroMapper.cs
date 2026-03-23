using BibliotecaComunitaria.Domain.Entities;
using BibliotecaComunitaria.Infrastructure.Persistence.SqlServer.Entities;

namespace BibliotecaComunitaria.Infrastructure.Mappers;

public static class LivroMapper
{
    public static Livro ToDomain(LivroEntity entity)
    {
        return new Livro(
            entity.Id,
            entity.Titulo,
            entity.Autor,
            entity.AnoPublicacao,
            entity.QuantidadeDisponivel);
    }

    public static LivroEntity ToEntity(Livro domain)
    {
        return new LivroEntity
        {
            Id = domain.Id,
            Titulo = domain.Titulo,
            Autor = domain.Autor,
            AnoPublicacao = domain.AnoPublicacao,
            QuantidadeDisponivel = domain.QuantidadeDisponivel
        };
    }

    public static void UpdateEntity(Livro domain, LivroEntity entity)
    {
        entity.Titulo = domain.Titulo;
        entity.Autor = domain.Autor;
        entity.AnoPublicacao = domain.AnoPublicacao;
        entity.QuantidadeDisponivel = domain.QuantidadeDisponivel;
    }
}