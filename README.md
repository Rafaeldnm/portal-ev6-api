# Portal EV6 API

API backend do Portal EV6, desenvolvida em .NET 8 seguindo princípios de Clean Architecture.

## Estrutura do Projeto

O projeto está organizado em camadas seguindo os princípios de Clean Architecture:

- **Portal.EV6.API**: Camada de apresentação/API
- **Portal.EV6.Aplicacao**: Camada de aplicação com regras de negócio
- **Portal.EV6.Dominio**: Camada de domínio com entidades e interfaces
- **Portal.EV6.DataTransfer**: DTOs para transferência de dados
- **Portal.EV6.Infrastructure**: Implementações de infraestrutura e acesso a dados

## Configuração do Ambiente

### Pré-requisitos

- .NET SDK 8.0 ou superior
- SQL Server (local ou remoto)

### Configuração do Banco de Dados

1. Atualize a string de conexão no arquivo `appsettings.json`
2. Execute os scripts de criação do banco de dados em `Infrastructure/Scripts`

### Executando o Projeto

```bash
# Restaurar pacotes
dotnet restore

# Compilar o projeto
dotnet build

# Executar a API
cd src/Portal.EV6.API
dotnet run
```

## Funcionalidades

- Autenticação e Autorização com JWT
- Gestão de Investimentos Públicos
- Categorização de Investimentos
- Análise de Dados e Gráficos

## Desenvolvimento

Para contribuir com o projeto:

1. Crie um branch para sua feature
```bash
git checkout -b feature/nome-da-feature
```

2. Faça commit das suas alterações
```bash
git commit -m "Descrição das alterações"
```

3. Envie para o repositório
```bash
git push origin feature/nome-da-feature
```

## Boas Práticas

- Siga os princípios SOLID
- Mantenha a arquitetura limpa
- Documente alterações significativas
- Escreva testes para novas funcionalidades
