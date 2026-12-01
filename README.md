# Gerenciamento de Veículos

## Configuração do banco de dados

1. Em seu servidor, execute o script `database/01_create_database.sql`.
2. Conectado ao banco `vehicle_management`, execute o script `database/02_create_schema.sql`.

## Configuração da aplicação

1. Na pasta `VehicleManagement.UI`, copie `appsettings.example.json` para `appsettings.json`.
2. Ajuste a connection string alterando o Password com a senha de seu servidor.

## Executando

```
dotnet run --project VehicleManagement.UI
```

## Testes unitários

Os dois testes ficam em `VehicleManagement.Tests/Services` e usam Moq para simular os repositórios:

| Teste | Regra validada |
|---|---|
| `BrandServiceTests` (nome vazio) | **Nome da marca obrigatório** |
| `VehicleServiceTests` (sem marca) | **Veículo deve possuir marca**|

## Executando os testes

```
dotnet test
```

