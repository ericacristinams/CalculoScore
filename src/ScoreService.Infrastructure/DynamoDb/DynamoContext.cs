namespace ScoreService.Infrastructure.DynamoDb;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;

public class DynamoContext
{
    public IAmazonDynamoDB Client { get; }
    public DynamoDBContext Context { get; }
    public DynamoContext(IAmazonDynamoDB client)
    {
        Client = client;
        Context = new DynamoDBContext(client);
    }
}