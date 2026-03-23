using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BibliotecaComunitaria.Infrastructure.Persistence.Mongo.Documents;

public class EmprestimoReadModel
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid LivroId { get; set; }

    public string LivroTitulo { get; set; } = string.Empty;
    public DateTime DataEmprestimo { get; set; }
    public DateTime? DataDevolucao { get; set; }
    public string Status { get; set; } = string.Empty;
}