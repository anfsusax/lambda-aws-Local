using Amazon.Lambda.APIGatewayEvents;
using lambda_aws_treinamento.Models;

namespace  lambda_aws_treinamento.Services
{
    public interface IProduto
    {

        Task<ProdutoResponse> ProcessarPedido(ProdutoResquest request);
 
    }
}

