# 🚀 AWS Lambda com C# - Projeto de Aprendizado

Bem-vindo ao projeto de aprendizado de AWS Lambda com C#! Este projeto foi criado para ensinar como desenvolver, testar localmente e fazer deploy de funções Lambda usando .NET e C#.

## 📖 Sobre o Projeto

Este projeto demonstra como criar uma função AWS Lambda que processa requisições HTTP através do API Gateway. A função recebe dados de produtos, processa pedidos e retorna respostas estruturadas em JSON.

### O que você vai aprender:

- ✅ Como criar uma função AWS Lambda em C#
- ✅ Como estruturar um projeto Lambda com Dependency Injection
- ✅ Como testar funções Lambda localmente sem precisar fazer deploy
- ✅ Como trabalhar com eventos do API Gateway
- ✅ Como fazer deploy para AWS
- ✅ Boas práticas de desenvolvimento com .NET

## 🎯 O que é AWS Lambda?

AWS Lambda é um serviço de computação serverless que permite executar código sem provisionar ou gerenciar servidores. É como ter um assistente que está sempre pronto para executar tarefas específicas quando você precisa, sem precisar manter uma máquina ligada o tempo todo.

**Analogia:** Imagine que você precisa de alguém para processar pedidos em uma loja. Em vez de contratar um funcionário em tempo integral (servidor tradicional), você tem um assistente que aparece instantaneamente quando um cliente faz um pedido, processa tudo rapidamente e desaparece até o próximo pedido. Você só paga pelo tempo que ele realmente trabalhou!

## 📁 Estrutura do Projeto

```
lambda-aws/
├── lambda-aws-treinamento/          # Projeto principal da Lambda
│   ├── Function.cs                  # Handler principal da função Lambda
│   ├── Models/                      # Modelos de dados
│   │   ├── ProdutoResquest.cs      # Modelo de entrada
│   │   └── ProdutoResponse.cs      # Modelo de saída
│   ├── Services/                    # Serviços de negócio
│   │   ├── IProduto.cs             # Interface do serviço
│   │   └── ProdutoService.cs       # Implementação do serviço
│   └── aws-lambda-tools-defaults.json  # Configurações de deploy
│
└── LambdaTest/                      # Projeto de teste local
    └── Program.cs                   # Programa para testar a Lambda localmente
```

## 🔧 Pré-requisitos

Antes de começar, certifique-se de ter instalado:

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) ou superior
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/) com extensão C#
- [AWS CLI](https://aws.amazon.com/cli/) (opcional, apenas para deploy)
- [Amazon.Lambda.Tools](https://github.com/aws/aws-extensions-for-dotnet-cli) (para deploy)

## 🚀 Como Começar

### 1. Clonar e Restaurar Dependências

```bash
# Clone o repositório (se aplicável)
git clone <seu-repositorio>

# Navegue até a pasta do projeto
cd lambda-aws

# Restaure as dependências NuGet
dotnet restore
```

### 2. Entender a Estrutura

#### Function.cs - O Coração da Lambda

O arquivo `Function.cs` contém a função principal que será executada quando a Lambda for invocada. Ele:

- Configura o Dependency Injection para gerenciar serviços
- Processa requisições HTTP do API Gateway
- Roteia requisições para os endpoints corretos
- Trata erros e retorna respostas apropriadas

```csharp
public async Task<APIGatewayProxyResponse> FunctionHandler(
    APIGatewayProxyRequest request, 
    ILambdaContext context)
```

#### Models - Estrutura de Dados

- **ProdutoResquest**: Representa os dados de entrada (nome, preço, quantidade)
- **ProdutoResponse**: Representa a resposta após processamento

#### Services - Lógica de Negócio

O `ProdutoService` contém a lógica de processamento de pedidos, incluindo validações e cálculos.

## 🧪 Testando Localmente

Uma das grandes vantagens deste projeto é poder testar a Lambda **localmente** sem precisar fazer deploy para AWS!

### Executando o Teste Local

```bash
# Navegue até o projeto de teste
cd LambdaTest

# Execute o teste
dotnet run
```

### O que acontece no teste?

1. O programa cria uma instância da função Lambda
2. Simula um contexto Lambda (MockLambdaContext)
3. Cria uma requisição HTTP simulada (APIGatewayProxyRequest)
4. Invoca a função Lambda localmente
5. Exibe o resultado no console

### Exemplo de Saída

```
Testando Lambda local
Invocando a função Lambda...

Status Code: 200
Conteúdo do Retorno:
{
  "sucesso": true,
  "mensagem": "Pedido processado com sucesso",
  "idGuid": "...",
  "nome": "Produto de Teste",
  "preco": 199.98,
  "quantidades": 2,
  "precoTotal": 199.98
}

Teste concluído.
```

### Personalizando o Teste

Você pode modificar o método `TestProdutoLambda` em `LambdaTest/Program.cs` para testar diferentes cenários:

- Diferentes produtos
- Valores inválidos (quantidade zero, preço negativo)
- Diferentes endpoints
- Diferentes métodos HTTP

## 📦 Fazendo Deploy para AWS

### 1. Instalar Amazon.Lambda.Tools

```bash
dotnet tool install -g Amazon.Lambda.Tools
```

Se já estiver instalado, atualize:

```bash
dotnet tool update -g Amazon.Lambda.Tools
```

### 2. Configurar Credenciais AWS

Configure suas credenciais AWS usando um dos métodos:

**Opção A - AWS CLI:**
```bash
aws configure
```

**Opção B - Variáveis de Ambiente:**
```bash
export AWS_ACCESS_KEY_ID=sua-chave
export AWS_SECRET_ACCESS_KEY=sua-chave-secreta
export AWS_REGION=us-east-1
```

### 3. Fazer Deploy

```bash
# Navegue até o projeto Lambda
cd lambda-aws-treinamento

# Faça o deploy
dotnet lambda deploy-function lambda-aws-treinamento
```

Durante o deploy, você será solicitado a:
- Escolher ou criar um perfil AWS
- Selecionar uma região
- Confirmar as configurações

### 4. Configurar API Gateway

Após o deploy, você precisará configurar o API Gateway para invocar sua Lambda:

1. Acesse o console AWS → API Gateway
2. Crie uma nova API REST
3. Crie um recurso `/produtos`
4. Crie um método POST
5. Configure a integração para apontar para sua Lambda
6. Faça o deploy da API

## 🔍 Entendendo os Componentes

### Dependency Injection

O projeto usa `Microsoft.Extensions.DependencyInjection` para gerenciar dependências. Isso permite:

- Testabilidade: Fácil criar mocks para testes
- Manutenibilidade: Código mais organizado e desacoplado
- Escalabilidade: Fácil adicionar novos serviços

### Logging

O projeto usa `Microsoft.Extensions.Logging` para registrar eventos. Os logs aparecem no CloudWatch quando a Lambda está em produção.

### Serialização JSON

O projeto usa `System.Text.Json` para serializar/desserializar objetos. A configuração permite:

- Case-insensitive: Aceita propriedades em diferentes casos
- Trailing commas: Permite vírgulas no final
- Comentários: Ignora comentários no JSON

## 📝 Endpoints Disponíveis

### POST /produtos

Processa um pedido de produto.

**Request Body:**
```json
{
  "idGuid": "123e4567-e89b-12d3-a456-426614174000",
  "nome": "Produto Exemplo",
  "preco": 99.99,
  "quantidades": 2
}
```

**Response (200 OK):**
```json
{
  "sucesso": true,
  "mensagem": "Pedido processado com sucesso",
  "idGuid": "123e4567-e89b-12d3-a456-426614174000",
  "nome": "Produto Exemplo",
  "preco": 199.98,
  "quantidades": 2,
  "precoTotal": 199.98
}
```

**Response (400 Bad Request):**
```json
{
  "error": "Corpo da requisição inválido",
  "message": "..."
}
```

## 🎓 Conceitos Importantes

### Cold Start vs Warm Start

- **Cold Start**: Primeira execução após um período de inatividade. Pode levar alguns segundos.
- **Warm Start**: Execuções subsequentes são mais rápidas porque o ambiente já está inicializado.

### Timeout e Memória

Configure no arquivo `aws-lambda-tools-defaults.json`:
- `function-timeout`: Tempo máximo de execução (padrão: 30 segundos)
- `function-memory-size`: Memória alocada (padrão: 512 MB)

### Custo

AWS Lambda cobra por:
- Número de requisições
- Tempo de execução (em milissegundos)
- Memória alocada

O [Free Tier](https://aws.amazon.com/lambda/pricing/) oferece 1 milhão de requisições gratuitas por mês!

## 🐛 Troubleshooting

### Erro: "Unable to find handler"

Verifique se o `function-handler` em `aws-lambda-tools-defaults.json` está correto:
```
lambda-aws-treinamento::lambda_aws_treinamento.Function::FunctionHandler
```

### Erro: "Access Denied"

Certifique-se de que suas credenciais AWS têm permissões para:
- Criar funções Lambda
- Criar roles IAM
- Criar CloudWatch Log Groups

### Teste local não funciona

Certifique-se de que:
- O projeto `LambdaTest` referencia o projeto `lambda-aws-treinamento`
- Todas as dependências NuGet foram restauradas
- Você está executando na versão correta do .NET

## 📚 Próximos Passos

Agora que você entendeu o básico, que tal expandir o projeto?

1. **Adicionar mais endpoints**: GET, PUT, DELETE
2. **Integrar com banco de dados**: DynamoDB ou RDS
3. **Adicionar autenticação**: AWS Cognito ou API Keys
4. **Implementar testes unitários**: xUnit ou NUnit
5. **Adicionar validações**: FluentValidation
6. **Configurar CI/CD**: GitHub Actions ou AWS CodePipeline

## 🤝 Contribuindo

Este é um projeto de aprendizado! Sinta-se à vontade para:
- Fazer fork
- Adicionar melhorias
- Corrigir bugs
- Sugerir novos recursos

## 📄 Licença

Este projeto é para fins educacionais. Use livremente para aprender!

## 🔗 Recursos Úteis

- [Documentação AWS Lambda](https://docs.aws.amazon.com/lambda/)
- [AWS Lambda com .NET](https://docs.aws.amazon.com/lambda/latest/dg/lambda-csharp.html)
- [Amazon.Lambda.Tools](https://github.com/aws/aws-extensions-for-dotnet-cli)
- [API Gateway Events](https://github.com/aws/aws-lambda-dotnet/tree/master/Libraries/src/Amazon.Lambda.APIGatewayEvents)

---

**Desenvolvido com ❤️ para aprendizado de AWS Lambda e C#**

Se este projeto te ajudou, considere dar uma ⭐ no repositório!
