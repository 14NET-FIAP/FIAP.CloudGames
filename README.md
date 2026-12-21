# FIAP Cloud Games (FCG) — Fase 1

API REST em **.NET 8** para cadastro de usuários, catálogo de jogos, promoções e biblioteca de jogos adquiridos. Este MVP é a base da plataforma **FIAP Cloud Games**, que terá matchmaking e gerenciamento de servidores nas próximas fases.

Projeto entregue no **Tech Challenge — Fase 1** da Pós Tech FIAP (.NET).

---

## Sumário

- [Objetivos](#objetivos)
- [Equipe e links da entrega](#equipe-e-links-da-entrega)
- [Funcionalidades](#funcionalidades)
- [Tecnologias](#tecnologias)
- [Arquitetura](#arquitetura)
- [Domain-Driven Design](#domain-driven-design)
- [Pré-requisitos](#pré-requisitos)
- [Como executar](#como-executar)
- [Autenticação e usuário administrador](#autenticação-e-usuário-administrador)
- [Endpoints](#endpoints)
- [Documentação da API (Swagger)](#documentação-da-api-swagger)
- [Tratamento de erros e logs](#tratamento-de-erros-e-logs)
- [Testes](#testes)
- [Atendimento aos requisitos](#atendimento-aos-requisitos)

---

## Objetivos

- Disponibilizar uma **API REST** para gerenciar usuários e os jogos que eles adquiriram.
- Garantir **persistência de dados** com Entity Framework Core e migrations.
- Aplicar **qualidade de software**: testes unitários, validações de domínio, tratamento centralizado de erros e logs estruturados.
- Organizar o código seguindo os princípios de **DDD**, preparando a base para as próximas fases do projeto.

## Equipe e links da entrega

| Item | Link / Informação |
|---|---|
| Grupo | Grupo 19 |
| Integrantes (Discord) | Daniel Fernandes Cardoso, Eduardo Kumagai Rocha, Eric Brianez Giannetti, Steyce Saraiva Lazarevitch, VICENZO CORDEIRO CONTI  |
| Integrantes (RM) | Eric(RM379353) - Eduardo(RM379348)  |
| Documentação DDD (Event Storming / Miro) | https://miro.com/app/board/uXjVERVmBlE=/?share_link_id=626926581875 |
| Vídeo de demonstração | _preencher_ |
| Repositório | https://github.com/14NET-FIAP/FIAP.CloudGames |

## Funcionalidades

**Usuários**
- Cadastro público com nome, e-mail e senha.
- Validação de e-mail e de **senha segura**: mínimo de 8 caracteres, com letras, números e caracteres especiais.
- Consulta, atualização parcial e desativação pelo próprio usuário ou por um administrador.
- Listagem de todos os usuários (somente administrador).

**Autenticação e autorização**
- Login com e-mail e senha, que retorna um **token JWT**.
- Dois níveis de acesso:
  - **Usuário**: acessa a plataforma, o catálogo e a própria biblioteca de jogos.
  - **Administrador**: cadastra jogos, administra usuários e bibliotecas e cria promoções.

**Jogos**
- Listagem dos jogos ativos já com o **preço final**, calculado com o maior desconto de promoção vigente.
- Cadastro, atualização e desativação (somente administrador).

**Promoções** (somente administrador)
- Cadastro, listagem, atualização e desativação de promoções com percentual de desconto (0 a 100) e período de vigência.

**Biblioteca**
- O usuário adiciona jogos à própria biblioteca e a consulta.
- O preço pago é registrado. Se não for informado, é calculado a partir do preço atual com o maior desconto ativo.
- O administrador pode consultar, incluir e remover jogos da biblioteca de qualquer usuário.

## Tecnologias

| Tecnologia | Uso |
|---|---|
| .NET 8 / ASP.NET Core | API com Controllers MVC |
| Entity Framework Core 8 (SQL Server) | Persistência e migrations |
| Dapper | Consultas de leitura de alta performance (listagens) |
| MongoDB | Armazenamento dos logs estruturados da aplicação |
| JWT Bearer | Autenticação e autorização |
| Swagger (Swashbuckle) | Documentação dos endpoints |
| xUnit + Moq | Testes unitários |

## Arquitetura

Monolito organizado em camadas, conforme pedido para o MVP:

```
FIAP.CloudGames.sln
├── FIAP.CloudGames/                    # API: controllers, middlewares, filtros de autorização, Swagger, GraphQL, configurações
├── FIAP.CloudGames.Application/        # Casos de uso: services, DTOs, mapeamentos
├── FIAP.CloudGames.Domain/             # Entidades, value objects, enums, exceções e contratos de repositório
├── FIAP.CloudGames.DataBase/           # EF Core: DbContext, configurações, migrations, repositórios (EF + Dapper)
├── FIAP.CloudGames.Infra/              # JWT e hash de senha, fábrica de conexão SQL, logger para MongoDB
├── FIAP.CloudGames.Domain.Tests/       # Testes unitários do domínio
├── FIAP.CloudGames.Application.Tests/  # Testes unitários dos services
└── FIAP.CloudGames.API.Tests/          # Testes do documento OpenAPI (Swagger)
```

Fluxo de uma requisição: `Controller → Service (Application) → Entidades/Value Objects (Domain) → Repositório (DataBase) → SQL Server`.

## Domain-Driven Design

- **Entidades** com construtores e métodos que protegem suas regras (`User`, `Game`, `Promotion`, `UserLibrary`). Os setters são privados e o estado só muda por métodos como `Update` e `Deactivate`.
- **Value Objects** para regras de validação reutilizáveis: `EmailValueObject` e `PasswordValueObject`.
- **Exceções de domínio** (`DomainException`, `DuplicateEntityException`) para violações de regra de negócio.
- **Contratos de repositório** definidos no domínio e implementados na camada de dados.
- **Read models** (`GameListRow`, `UserLibraryItemRow`, etc.) separam as consultas de leitura (Dapper) do modelo de escrita (EF Core).
- **Padrão Result** (`Result`, `Result<T>`, `ResultList<T>`) para retornar sucesso ou falha sem usar exceções no fluxo normal.

O Event Storming dos fluxos de **criação de usuários** e **criação de jogos** e os demais diagramas estão na documentação DDD (link na tabela [Equipe e links da entrega](#equipe-e-links-da-entrega)).

## Pré-requisitos

- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server** (a configuração padrão usa `localhost\SQLEXPRESS` com autenticação do Windows)
- **MongoDB** em `mongodb://localhost:27017`, usado para gravar os logs
- Ferramenta do EF Core para aplicar as migrations:

```powershell
dotnet tool install --global dotnet-ef
```

## Como executar

**1. Clonar o repositório**

```powershell
git clone https://github.com/14NET-FIAP/FIAP.CloudGames.git
```

```powershell
cd FIAP.CloudGames
```

**2. Revisar as configurações** em `FIAP.CloudGames/appsettings.json`:

```json
"ConnectionStrings": {
  "SqlServer": "Server=localhost\\SQLEXPRESS;Database=FIAP_CloudGames;Trusted_Connection=True;TrustServerCertificate=True;"
},
"MongoDb": {
  "ConnectionString": "mongodb://localhost:27017",
  "DatabaseName": "FIAP_CloudGames",
  "LogsCollectionName": "ApplicationLogs"
},
"Jwt": {
  "SecretKey": "<chave>",
  "Issuer": "FIAP.CloudGames",
  "Audience": "FIAP.CloudGames.Users",
  "ExpirationInDays": 2
}
```

Ajuste a connection string se o seu SQL Server tiver outra instância ou usar usuário e senha.

> Subir um MongoDB local com Docker (opcional):
>
> ```powershell
> docker run -d --name fcg-mongo -p 27017:27017 mongo
> ```

**3. Criar o banco de dados com as migrations**

```powershell
dotnet ef database update --project FIAP.CloudGames.DataBase --startup-project FIAP.CloudGames
```

As migrations criam as tabelas `User`, `Game`, `Promotion` e `UserLibrary` e inserem o usuário administrador inicial.

**4. Executar a API**

```powershell
dotnet run --project FIAP.CloudGames --launch-profile https
```

**5. Abrir o Swagger:** https://localhost:7161/swagger (ou http://localhost:5105/swagger)

O Swagger fica disponível no ambiente `Development`, que já é o padrão dos perfis de execução. Para verificar se a API está no ar, use `GET /health`.

## Autenticação e usuário administrador

As migrations criam um administrador para o primeiro acesso:

| Campo | Valor |
|---|---|
| E-mail | `admin@fiapcloudgames.com` |
| Senha | `Admin@123` |

Usuários criados por `POST /api/Users` recebem o perfil **Usuário**.

**Como se autenticar no Swagger**

1. Chame `POST /api/Auth/login`:
   ```json
   { "email": "admin@fiapcloudgames.com", "password": "Admin@123" }
   ```
2. Copie o token retornado no campo `value`.
3. Clique em **Authorize** e cole apenas o token, sem o prefixo `Bearer`.

O perfil vai no token (claim `Actor`) e é verificado pelos filtros `[IsAdmin]` e `[IsSelfOrAdmin]`.

## Endpoints

| Método | Rota | Acesso | Descrição |
|---|---|---|---|
| GET | `/health` | Público | Status da API |
| POST | `/api/Auth/login` | Público | Login; retorna o token JWT |
| POST | `/api/Users` | Público | Cadastro de usuário |
| GET | `/api/Users` | Admin | Lista os usuários |
| GET | `/api/Users/{id}` | Próprio usuário ou Admin | Consulta um usuário |
| PUT | `/api/Users/{id}` | Próprio usuário ou Admin | Atualização parcial do usuário |
| DELETE | `/api/Users/{id}` | Próprio usuário ou Admin | Desativa o usuário |
| GET | `/api/Games` | Autenticado | Lista os jogos ativos com o preço final |
| POST | `/api/Games` | Admin | Cadastra um jogo |
| PUT | `/api/Games/{id}` | Admin | Atualiza um jogo |
| DELETE | `/api/Games/{id}` | Admin | Desativa um jogo |
| GET | `/api/Promotions` | Admin | Lista as promoções |
| POST | `/api/Promotions` | Admin | Cria uma promoção |
| PUT | `/api/Promotions/{id}` | Admin | Atualiza uma promoção |
| DELETE | `/api/Promotions/{id}` | Admin | Desativa uma promoção |
| GET | `/api/Library` | Autenticado | Biblioteca do usuário logado |
| POST | `/api/Library` | Autenticado | Adiciona um jogo à própria biblioteca |
| GET | `/api/Library/{userId}` | Admin | Biblioteca de um usuário |
| POST | `/api/Library/{userId}` | Admin | Adiciona um jogo à biblioteca de um usuário |
| DELETE | `/api/Library/{gameId}/{userId}` | Admin | Remove um jogo da biblioteca de um usuário |
| POST | `/graphql` | Conforme a consulta | Consulta jogos, promoções, usuários e bibliotecas com filtros, ordenação e escolha de campos |
| GET | `/graphql/schema.graphql` | Público | Baixa o schema GraphQL |

**Consultas GraphQL**

| Consulta | Acesso | Descrição |
|---|---|---|
| `games` | Autenticado | Jogos ativos com o preço final |
| `promotions` | Admin | Promoções ativas e desativadas |
| `users` | Admin | Usuários ativos |
| `user(id)` | Próprio usuário ou Admin | Consulta um usuário |
| `library` | Autenticado | Biblioteca do usuário logado |
| `userLibrary(userId)` | Admin | Biblioteca de um usuário |

**Exemplos de corpo de requisição**

Cadastro de usuário:
```json
{ "name": "Maria Silva", "email": "maria@email.com", "password": "Senha@123" }
```

Cadastro de jogo:
```json
{ "title": "Algoritmos Quest", "description": "Aprenda algoritmos jogando", "price": 59.90, "releaseDate": "2026-01-15" }
```

Cadastro de promoção:
```json
{ "discountPercentage": 20, "startDate": "2026-12-01", "endDate": "2026-12-31", "gameId": "<id do jogo>" }
```

Adicionar jogo à biblioteca (`pricePaid` é opcional):
```json
{ "gameId": "<id do jogo>" }
```

## Documentação da API (Swagger)

O Swagger cobre todos os endpoints REST e o GraphQL. Cada operação informa o perfil de acesso, as regras de negócio, os exemplos de requisição e todas as respostas possíveis, com um exemplo para cada mensagem de erro.

A maior parte da documentação é derivada do código, para não ficar desatualizada:

| O que é documentado | De onde vem |
|---|---|
| Resumos, regras, descrições e exemplos | Comentários XML dos controllers, DTOs e tipos do domínio |
| Perfil de acesso, cadeado, 401 e 403 | Atributos `[Authorize]`, `[AllowAnonymous]`, `[IsAdmin]` e `[IsSelfOrAdmin]` |
| Limites dos campos (tamanho mínimo, faixa de valores) | Constantes do domínio, como `Promotion.MaxDiscountPercentage` |
| Exemplos de erro | Atributo `[ProducesError]`, com as mesmas constantes de mensagem usadas nos services e DTOs |
| GraphQL | `GraphQlDocumentFilter`, pois o HotChocolate não é visível para o Swashbuckle |

As camadas Application e Domain não dependem do Swashbuckle: têm apenas comentários XML. A configuração fica em `Config/SwaggerConfiguration.cs` e os filtros, na pasta `Swagger/` da API.

**Ao criar um endpoint**, adicione `<summary>`, `<remarks>` com as regras, `<response>` para cada status, `[ProducesResponseType]` para o sucesso e `[ProducesError]` para os erros. O projeto `FIAP.CloudGames.API.Tests` falha se faltar resumo, descrição de campo ou exemplo de erro.

## Tratamento de erros e logs

- **`ExceptionHandlingMiddleware`**: captura exceções e respostas de erro sem corpo e devolve sempre o mesmo formato JSON, com um `traceId` para rastreio:
  ```json
  { "isSuccess": false, "message": "Apenas Administradores podem executar essa função", "traceId": "..." }
  ```
  `DomainException` vira **400**, `KeyNotFoundException` vira **404** e erros inesperados viram **500**, sem expor detalhes internos.
- **`InvalidModelStateResponseFactory`**: erros de validação dos DTOs (`IValidatableObject`) são devolvidos no mesmo formato.
- **`RequestLoggingMiddleware`**: registra método, rota, status, tempo de resposta e usuário de cada requisição.
- **Logs estruturados no MongoDB**: um `ILoggerProvider` próprio envia os logs para uma fila em memória, e um `BackgroundService` os grava em lote na coleção `ApplicationLogs`, sem atrasar as requisições. Os níveis gravados são configurados em `Logging:MongoDb` no `appsettings.json`.

## Testes

Os testes usam **xUnit** e **Moq** e estão em três projetos:

- **`FIAP.CloudGames.Domain.Tests`**: regras das entidades (`Game`, `Promotion`, `User`), value objects de e-mail e senha e o padrão `Result`.
- **`FIAP.CloudGames.Application.Tests`**: services de autenticação, usuários, jogos, promoções e biblioteca, com repositórios simulados, e a validação do administrador inicial.
- **`FIAP.CloudGames.API.Tests`**: documento OpenAPI, verificando se todos os endpoints estão documentados e se acesso, limites e exemplos refletem o código.

Para executar:

```powershell
dotnet test
```

Resultado atual: **120 testes aprovados** (56 de domínio, 50 de aplicação e 14 de API).

## Atendimento aos requisitos

| Requisito | Situação |
|---|---|
| Cadastro com nome, e-mail e senha | ✅ |
| Validação de e-mail e senha segura | ✅ `EmailValueObject` / `PasswordValueObject` |
| Autenticação JWT | ✅ |
| Perfis Usuário e Administrador | ✅ `[IsAdmin]` / `[IsSelfOrAdmin]` |
| Monolito | ✅ |
| Entity Framework Core + migrations | ✅ SQL Server |
| (Opcional) MongoDB | ✅ Usado para os logs estruturados |
| (Opcional) Dapper | ✅ Listagens de jogos, promoções, usuários e biblioteca |
| Controllers MVC | ✅ |
| Middleware de erros e logs estruturados | ✅ |
| Swagger | ✅ Todos os endpoints REST e o GraphQL, com regras, exemplos de erro e token Bearer |
| (Opcional) GraphQL | ✅ |
| Testes unitários das regras de negócio | ✅ 120 testes |
| TDD/BDD em pelo menos um módulo | ✅ Testes de domínio e services (_indicar o módulo feito com TDD_) |
| DDD: entidades, value objects e regras no domínio | ✅ |
| Event Storming (criação de usuários e jogos) | 📄 Ver documentação DDD |
