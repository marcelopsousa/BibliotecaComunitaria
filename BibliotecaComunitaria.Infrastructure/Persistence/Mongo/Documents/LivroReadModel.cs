using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BibliotecaComunitaria.Infrastructure.Persistence.Mongo.Documents;

public class LivroReadModel
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int AnoPublicacao { get; set; }
    public int QuantidadeDisponivel { get; set; }
}