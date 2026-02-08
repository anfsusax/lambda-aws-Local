using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using lambda_aws_treinamento;
using System.Text.Json;

class Program
{
    static async Task Main()
    {
        // Lambda expression to calculate the square of a number
        Console.WriteLine($"Testando Lambda local");

        var function = new Function();
        var context = new MockLambdaContext();

        Console.WriteLine($"Invocando a função Lambda...");
        //await TestProdutoLambda(function, context);
        var response = await TestProdutoLambda(function, context);

        // Imprime o Status Code e o Body (o JSON de retorno)
        Console.WriteLine($"\nStatus Code: {response.StatusCode}");
        Console.WriteLine("Conteúdo do Retorno:");
        Console.WriteLine(response.Body);

        Console.WriteLine("\nTeste concluído.");

        Console.WriteLine("Teste concluído.");

    }
    static async Task<APIGatewayProxyResponse> TestProdutoLambda(Function function, ILambdaContext context)
    {
        var produtoRequest = new
        {
            IdGuid = Guid.NewGuid(),
            Nome = "Produto de Teste",
            Preco = 99.99m,
            Quantidades = 2
        };

        var request = new APIGatewayProxyRequest
        {
            HttpMethod = "POST",
            Path = "/produtos",
            Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } },
            Body = JsonSerializer.Serialize(produtoRequest),
            IsBase64Encoded = false
        };

        // Chame o handler da sua função e retorne o resultado
        return await function.FunctionHandler(request, context);
    }
    static void PrintResponse(APIGatewayProxyResponse response)
    {
        Console.WriteLine($"   Status Code: {response.StatusCode}");

        if (!string.IsNullOrEmpty(response.Body))
        {
            try
            {
                var jsonDoc = JsonDocument.Parse(response.Body);
                var formattedJson = JsonSerializer.Serialize(jsonDoc, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                Console.WriteLine($"   Response Body:");
                Console.WriteLine($"   {formattedJson.Replace("\n", "\n   ")}");
            }
            catch
            {
                Console.WriteLine($"   Response Body: {response.Body}");
            }
        }

        if (response.StatusCode >= 200 && response.StatusCode < 300)
        {
            Console.WriteLine("   ✅ Sucesso!");
        }
        else
        {
            Console.WriteLine("   ❌ Erro!");
        }
    }
}


public class MockLambdaContext : ILambdaContext
{

    public string AwsRequestId => Guid.NewGuid().ToString();

    public string FunctionName => "Produto Lambda";

    public string FunctionVersion => "1";
    public string InvokedFunctionArn => "arn:aws:lambda:us-east-1:123456789012:function:lambda-aws-treinamento";

    public int MemoryLimitInMB => 512;
    public string LogGroupName => "/aws/lambda/EcosignaLambda";
    public string LogStreamName => DateTime.UtcNow.ToString("yyyy/MM/dd");
    public ILambdaLogger Logger => new MockLogger();
    public TimeSpan RemainingTime => TimeSpan.FromMinutes(5);
    public IClientContext ClientContext => null!;
    public ICognitoIdentity Identity => null!;
}
class MockLogger : ILambdaLogger
{
    public void Log(string message)
    {
        Console.WriteLine($"   📝 {message}");
    }

    public void LogLine(string message)
    {
        Console.WriteLine($"   📝 {message}");
    }
}