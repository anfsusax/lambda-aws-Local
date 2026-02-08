namespace lambda_aws_treinamento.Models
{
    public class ProdutoResquest
    {
        public Guid IdGuid { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Quantidades { get; set; } 
    }
}
