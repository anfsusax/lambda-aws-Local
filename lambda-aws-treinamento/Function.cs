using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using lambda_aws_treinamento.Models;
using lambda_aws_treinamento.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace lambda_aws_treinamento;

public class Function
{

    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<Function> _logger;
 
 public Function()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
        _logger = _serviceProvider.GetRequiredService<ILogger<Function>>();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        services.AddLogging(builder =>
            builder.AddConsole()
            .SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information)
        );

        services.AddScoped<IProduto, ProdutoService>();
    }



    /// <summary>
    /// A simple function that takes a string and does a ToUpper
    /// </summary>
    /// <param name="input">The event for the Lambda function handler to process.</param>
    /// <param name="context">The ILambdaContext that provides methods for logging and describing the Lambda environment.</param>
    /// <returns></returns>
    public async Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
    {
        _logger.LogInformation($"Requisição recebida! : , {request.HttpMethod},{ request.Path}");

        try
        {
            var path = request.Path.ToLower();
            var method = request.HttpMethod.ToUpper();  

            if(path == "/produtos" && method == "POST")
            {
                return await ProcessarProduto(request);
            }

               return new APIGatewayProxyResponse
               {
                   StatusCode = 404,
                   Body = JsonSerializer.Serialize(new { error = "Endpoint não encontrado" }),
                   Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
               };
         
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar requisição");
            return new APIGatewayProxyResponse
            {
                StatusCode = 500,
                Body = JsonSerializer.Serialize(new { error = "Erro interno do servidor", message = ex.Message }),
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }

    }

    private async Task<APIGatewayProxyResponse> ProcessarProduto(APIGatewayProxyRequest request)
    {
        var service = _serviceProvider.GetRequiredService<IProduto>();

        _logger.LogInformation($"Processando pedido de produto...{request.Body}");

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            AllowTrailingCommas = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };

        ProdutoResquest? body = null;

        try
        {
            body = JsonSerializer.Deserialize<ProdutoResquest>(request.Body, jsonOptions);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Erro ao desserializar o corpo da requisição");
            return new APIGatewayProxyResponse
            {
                StatusCode = 400,
                Body = JsonSerializer.Serialize(new { error = "Corpo da requisição inválido", message = ex.Message }),
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        if (body == null)
        {
            return new APIGatewayProxyResponse
            {
                StatusCode = 400,
                Body = JsonSerializer.Serialize(new { error = "Corpo da requisição vazio ou inválido" }),
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        _logger.LogInformation($"Produto recebido: {body.Nome}, Preço: {body.Preco}, Quantidade: {body.Quantidades}");

        var resultado = await service.ProcessarPedido(body);
        return new APIGatewayProxyResponse
        {
            StatusCode = 200,
            Body = JsonSerializer.Serialize(resultado),
            Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
        };
    }
}
