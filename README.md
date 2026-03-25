# Brinquedos API – CP4

**FIAP – TDS | Professor: Dr. Marcel Stefan Wagner**

## Descrição

API REST em C# .NET 8 para gerenciamento de brinquedos, com Entity Framework Core + Oracle, Swagger e testes unitários com xUnit.

## Integrantes

| Nome | RM |
|------|----|
| Ranaldo José da Silva | RM559210 |
| Lucas da Ressurreição Barbosa  | RM560179 |
| Fabricio Jose da Silva  | RM560694 |
| Daniel Kendi Saijo Araki| RM553043|
| Jonas Kimio Isiki | RM560560|
| Marcos Vinicius Alves Marques | RM560475|


## Tecnologias

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 8 + Oracle.EntityFrameworkCore
- Swagger (Swashbuckle)
- xUnit + InMemory Database

## Tabela Oracle

```sql
TDS_TB_BRINQUEDOS (
  ID_BRINQUEDO    NUMBER PK,
  NOME_BRINQUEDO  VARCHAR2(100),
  TIPO_BRINQUEDO  VARCHAR2(50),
  CLASSIFICACAO   VARCHAR2(20),
  TAMANHO         VARCHAR2(20),
  PRECO           NUMBER(10,2)
)
```

## Como rodar

1. Execute `scripts/create_table_oracle.sql` no Oracle SQL Developer
2. Edite `ToyStoreAPI/appsettings.json` com suas credenciais Oracle
3. Abra `ToyStoreCP4.sln` no Visual Studio 2022
4. Pressione F5 — Swagger abre em `http://localhost:5000`

## Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /brinquedos | Lista todos |
| GET | /brinquedos/{id} | Busca por ID |
| POST | /brinquedos | Cadastra novo |
| PUT | /brinquedos/{id} | Atualiza |
| DELETE | /brinquedos/{id} | Remove |

## JSON de exemplo (POST)

```json
{
  "nomeBrinquedo": "Carrinho Hot Wheels",
  "tipoBrinquedo": "Veículo",
  "classificacao": "3+",
  "tamanho": "Pequeno",
  "preco": 29.90
}
```

## Testes Unitários

7 métodos com `[Fact]` em `ToyStoreAPI.Tests/BrinquedosControllerTests.cs`:

1. `Post_DeveCriarBrinquedo_RetornarCreated`
2. `GetAll_DeveRetornarTodosOsBrinquedos`
3. `GetById_DeveRetornarNotFound_QuandoIdNaoExiste`
4. `Put_DeveAtualizarBrinquedo_Existente`
5. `Delete_DeveRemoverBrinquedo_RetornarNoContent`
6. `Model_DeveSerInvalido_QuandoPrecoForZero`
7. `GetById_DeveRetornarBrinquedoCorreto`

Rodar: `ToyStoreAPI.Tests` ou **Test → Run All Tests** no Visual Studio.
