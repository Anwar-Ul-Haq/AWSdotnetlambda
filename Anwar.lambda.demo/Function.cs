using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace Anwar.lambda.demo;

public class Function
{
    
    /// <summary>
    /// A simple function that takes a string and does a ToUpper
    /// </summary>
    /// <param name="input">The event for the Lambda function handler to process.</param>
    /// <param name="context">The ILambdaContext that provides methods for logging and describing the Lambda environment.</param>
    /// <returns></returns>
    public async Task<User> FunctionHandler(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        request.PathParameters.TryGetValue("userId", out var userIdString); 
        Guid.TryParse(userIdString, out var userId);

        var dynamoDbContext = new DynamoDBContext(new AmazonDynamoDBClient());
        var user= await dynamoDbContext.LoadAsync<User>(userId);
        return user;
        //return input.Name.ToUpper();
    }
}

public class User
{
    public string Name { get; set; }
    public Guid Id { get; set; }
}