# Projeto Lambda AWS Treinamento

Este é o projeto principal da função Lambda.

Para documentação completa, instruções de uso e aprendizado, consulte o [README.md](../README.md) na raiz do projeto.

## Estrutura Rápida

- `Function.cs` - Handler principal da função Lambda
- `Models/` - Modelos de dados (Request/Response)
- `Services/` - Serviços de negócio
- `aws-lambda-tools-defaults.json` - Configurações de deploy

## Executar Teste Local

```bash
cd ../LambdaTest
dotnet run
```

## Fazer Deploy

```bash
dotnet lambda deploy-function lambda-aws-treinamento
```
