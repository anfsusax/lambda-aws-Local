namespace lambda_aws_treinamento.Services
{
    public class ProdutoResponse
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public Guid IdGuid { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Quantidades { get; set; }
        public decimal PrecoTotal { get; set; }
    }
}
