namespace ConsoleAppMongoDB
{
    using MongoDB.Driver;
    using MongoDB.Bson;

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //string mongoDbUrl = "mongodb+srv://teste:mB9lzIYR6mpC1SrS@cluster0.iurgocm.mongodb.net/?appName=Cluster0";

            //var client = new MongoClient(mongoDbUrl);
            //List<BsonDocument> dbList = client.ListDatabases().ToList();

            //foreach (var item in dbList)
            //{
            //    Console.WriteLine(item);
            //}

            const string connectionUri = "mongodb+srv://teste:mB9lzIYR6mpC1SrS@cluster0.iurgocm.mongodb.net/?appName=Cluster0";
            var settings = MongoClientSettings.FromConnectionString(connectionUri);
            // Set the ServerApi field of the settings object to set the version of the Stable API on the client
            settings.ServerApi = new ServerApi(ServerApiVersion.V1);
            // Create a new client and connect to the server
            var client = new MongoClient(settings);
            // Send a ping to confirm a successful connection
            try
            {
                var result = client.GetDatabase("admin").RunCommand<BsonDocument>(new BsonDocument("ping", 1));
                Console.WriteLine("Pinged your deployment. You successfully connected to MongoDB!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            //buscar collections    
            try
            {
                var collections = client.GetDatabase("Aula").ListCollectionNames().ToList();

                Console.WriteLine("Collections:");
                foreach (var name in collections)
                {
                    Console.WriteLine($"- {name}");
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex);
            }

            //buscar documentos de uma collection
            Console.WriteLine("SELECT");
            var collection = client.GetDatabase("Aula").GetCollection<BsonDocument>("Alunos");

            // traz tudo (cuidado em coleções grandes)
            var docs = collection.Find(FilterDefinition<BsonDocument>.Empty).ToList();

            Console.WriteLine($"Total: {docs.Count}");
            foreach (var doc in docs)
            {
                Console.WriteLine(doc.ToJson());
            }


            //buscar por um filtro específico
            Console.WriteLine("SELECT COM FILTRO");
            var filtro = Builders<BsonDocument>.Filter.Eq("idade", 20);
            var docsF = collection.Find(filtro).ToList();

            Console.WriteLine($"Total: {docsF.Count}");
            foreach (var doc in docsF)
            {
                Console.WriteLine(doc.ToJson());
            }

            //INSERT
            Console.WriteLine("INSERÇÃO");
            var docInsert = new BsonDocument
            {
                { "nome", "Fabrício" },
                { "idade", 36 },
                { "curso", "ADS" },
                { "notas", new BsonArray { 8.5, 7.0, 9.0 } }
            };

            collection.InsertOne(docInsert);

            Console.WriteLine("Inserido com _id: " + docInsert["_id"]);


            //UPDATE
            Console.WriteLine("UPDATE");

            // filtro: quem será atualizado
            var filtroUpdate = Builders<BsonDocument>.Filter.Eq("nome", "Maria Silva");

            // update: o que muda
            var update = Builders<BsonDocument>.Update
                .Set("curso", "ADS")
                .Set("idade", 20)
                .Set("updatedAt", DateTime.UtcNow);

            var resultUpdate = collection.UpdateOne(filtroUpdate, update);

            Console.WriteLine($"Matched: {resultUpdate.MatchedCount} | Modified: {resultUpdate.ModifiedCount}");

            //DELETE
            Console.WriteLine("DELETE");

            var filtroDelete = Builders<BsonDocument>.Filter.Eq("nome", "Maria Silva");

            var resultDelete = collection.DeleteOne(filtroDelete);

            Console.WriteLine($"Deletados: {resultDelete.DeletedCount}");

        }
    }
}
