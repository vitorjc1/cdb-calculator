# CDB Calculator

Solucao composta por:

- `CdbCalculator.Api`: Web API em .NET
- `CdbCalculator.Web`: frontend Angular CLI
- `CdbCalculator.Tests`: testes automatizados do backend

## Pre-requisitos

- Visual Studio 2022
- .NET SDK 10
- Node.js 22 ou superior
- npm

## Como executar no Visual Studio

1. Abra `CdbCalculator.sln`.
2. Selecione o perfil `API + Angular`.
3. Pressione `F5`.

Configuracao usada:

- a API sobe pelo projeto `CdbCalculator.Api`
- o frontend Angular sobe em desenvolvimento com o proxy configurado na API
- a solucao foi preparada para rodar os dois dentro do Visual Studio

URLs padrao de desenvolvimento:

- API HTTPS: `https://localhost:7230`
- API HTTP: `http://localhost:5054`
- Frontend: `http://localhost:4200`

## Como executar por terminal

Subir a API:

```bash
dotnet run --project CdbCalculator.Api --launch-profile https
```

Se precisar subir o Angular manualmente em outro terminal:

```bash
npm start --prefix CdbCalculator.Web
```

## Testes

Testes do backend:

```bash
dotnet test CdbCalculator.Tests/CdbCalculator.Tests.csproj -c Release
```

Testes do frontend:

```bash
npm test --prefix CdbCalculator.Web -- --watch=false
```

## Endpoint principal

```http
POST /api/cdb/calculate
```

Exemplo de request:

```json
{
  "initialValue": 1000.00,
  "months": 12
}
```

Exemplo de response:

```json
{
  "grossAmount": 1123.08,
  "netAmount": 1098.47
}
```
