using lambda_aws_treinamento.Models;
using Microsoft.Extensions.Logging;

namespace lambda_aws_treinamento.Services
{
    public class ProdutoService : IProduto
    {
        private readonly ILogger<ProdutoService> _logger;

        public ProdutoService(ILogger<ProdutoService> logger)
        {
            _logger = logger;
        }

        public async Task<ProdutoResponse> ProcessarPedido(ProdutoResquest request)
        {
            _logger.LogInformation("Processando pedido do produto: {Nome}", request.Nome);
             
            await Task.Delay(100);

            // Simulação de processamento do pedido
            var response = new ProdutoResponse
            {
                Sucesso = true,
                Mensagem = "Pedido processado com sucesso",
                IdGuid = request.IdGuid,
                Nome = request.Nome,
                Preco = request.Preco,
                Quantidades = request.Quantidades
            };

            if (request.Quantidades <= 0)
            {
                response.Sucesso = false;
                response.Mensagem = "Quantidade inválida. O pedido não pode ser processado.";
            }
            var random = new Random();
            if (random.Next(0, 10) < 2) // Simula uma falha aleatória em 20% dos casos
            {
                response.Sucesso = false;
                response.Mensagem = "Ocorreu um erro ao processar o pedido. Tente novamente mais tarde.";
            }
         
            var precoTotal = CalcularPrecoTotal(request.Preco, request.Quantidades);

            return new ProdutoResponse
            {
                Sucesso = response.Sucesso,
                Mensagem = response.Mensagem,
                IdGuid = response.IdGuid,
                Nome = response.Nome,
                Preco = precoTotal,
                Quantidades = response.Quantidades,
                PrecoTotal = precoTotal
            };
             
        }

        private decimal CalcularPrecoTotal(decimal preco, int quantidades)
        {
            return preco * quantidades;
        }
    }
}
