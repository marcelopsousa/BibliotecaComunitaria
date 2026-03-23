using BibliotecaComunitaria.Infrastructure.Persistence.Mongo.Documents;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace BibliotecaComunitaria.Infrastructure.Persistence.Mongo;

public class MongoContext
{
    private readonly IMongoDatabase _database;

    public MongoContext(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.Database);
    }

    public IMongoCollection<LivroReadModel> Livros =>
        _database.GetCollection<LivroReadModel>("livros");

    public IMongoCollection<EmprestimoReadModel> Emprestimos =>
        _database.GetCollection<EmprestimoReadModel>("emprestimos");
}