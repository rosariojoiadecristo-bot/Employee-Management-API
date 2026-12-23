# Employee Management API

Uma API REST desenvolvida com **C# e ASP.NET Core 8**, destinada ao gerenciamento de funcionários, utilizando **SQL Server** como sistema de gestão de base de dados e **Entity Framework Core** para persistência e manipulação dos dados.

O projeto aplica conceitos de desenvolvimento backend, arquitetura de APIs REST, injeção de dependência, separação de responsabilidades e containerização com Docker.

## Tecnologias utilizadas

| Tecnologia | Finalidade |
|---|---|
| C# | Linguagem de programação |
| ASP.NET Core 8 | Desenvolvimento da API REST |
| Entity Framework Core 8 | ORM e acesso a dados |
| SQL Server 2022 | Base de dados relacional |
| LINQ | Consulta e manipulação de dados |
| Swagger / OpenAPI | Documentação e testes da API |
| Docker | Containerização da aplicação |
| Docker Compose | Orquestração dos containers |
| Git / GitHub | Controlo de versões |

## Funcionalidades

A aplicação disponibiliza operações para gestão de funcionários:

- **Listar funcionários:** consulta todos os funcionários registados.
- **Consultar funcionário:** pesquisa um funcionário através do seu identificador (ID).
- **Cadastrar funcionário:** regista novos funcionários.
- **Atualizar funcionário:** permite modificar as informações de um funcionário.
- **Desativar funcionário:** altera o estado do funcionário para inativo.
- **Eliminar funcionário:** remove um funcionário da base de dados.

### Gestão de informações

Cada funcionário possui as seguintes informações:

- Identificador único (ID).
- Nome.
- Sobrenome.
- Departamento.
- Turno de trabalho.
- Estado (Ativo/Inativo).
- Data de criação.
- Data da última alteração.

### Departamentos disponíveis

- RH
- Financeiro
- Compras
- Atendimento
- Zeladoria

### Turnos disponíveis

- Manhã
- Tarde
- Noite

## Estrutura do projeto

```text
Employee Management API/
│
├── WebAPI_Video/
│   ├── Controllers/
│   │   └── FuncionarioController.cs
│   │
│   ├── DataContext/
│   │   └── ApplicationDbContext.cs
│   │
│   ├── Dtos/
│   │   └── FuncionarioResponseDto.cs
│   │
│   ├── Enums/
│   │   ├── DepartamentoEnum.cs
│   │   └── TurnoEnum.cs
│   │
│   ├── Migrations/
│   │
│   ├── Models/
│   │   ├── FuncionarioModel.cs
│   │   └── ServiceResponse.cs
│   │
│   ├── Service/
│   │   └── FuncionarioService/
│   │       ├── FuncionarioService.cs
│   │       └── IFuncionarioInterface.cs
│   │
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Dockerfile
│   └── Employee Management API.csproj
│
├── docker-compose.yml
├── docker-compose.override.yml
├── .example.env
└── .dockerignore
```

## Endpoints da API

A API disponibiliza os seguintes endpoints:

| Método HTTP | Endpoint | Descrição |
|---|---|---|
| GET | `/api/Funcionario/ListarTodosFuncionarios` | Listar todos os funcionários |
| GET | `/api/Funcionario/{id}/ConsultarFuncionario` | Consultar funcionário por ID |
| POST | `/api/Funcionario/CadastrarFuncionario` | Cadastrar funcionário |
| PUT | `/api/Funcionario/{id}/AtualizarFuncionario` | Atualizar funcionário |
| PATCH | `/api/Funcionario/{id}/DesativarFuncionario` | Desativar funcionário |
| DELETE | `/api/Funcionario/{id}/EliminarFuncionario` | Eliminar funcionário |

### Exemplo de requisição — Cadastro de funcionário

**POST**

`/api/Funcionario/CadastrarFuncionario`

Corpo da requisição (JSON):

```json
{
  "nome": "João",
  "sobrenome": "Silva",
  "departamento": "RH",
  "turno": "Manha"
}
```

### Exemplo de resposta

```json
{
  "dados": {
    "id": 1,
    "nome": "João",
    "sobrenome": "Silva",
    "departamento": "RH",
    "turno": "Manha",
    "ativo": true,
    "dataDeCriacao": "2026-12-23T10:00:00Z",
    "dataDeAlteracao": null
  },
  "mensagem": "Funcionário criado com sucesso.",
  "sucesso": true
}
```

## Documentação Swagger

A documentação interativa é disponibilizada através do Swagger / OpenAPI, permitindo visualizar os endpoints, consultar os parâmetros e testar as requisições diretamente no navegador.

### Capturas de ecrã

**Interface Swagger — Documentação dos endpoints**

![Swagger - Documentação da API](image.png)

**Interface Swagger — Operações da API**

![Swagger - Operações de funcionários](image-1.png)

> As imagens devem estar guardadas na raiz do repositório com os nomes `image.png` e `image-1.png`.

## Como executar o projeto localmente

### 1. Pré-requisitos

Antes de executar o projeto, certifica-te de que tens instalado:

- .NET 8 SDK.
- SQL Server 2022 ou compatível.
- Visual Studio 2022 ou Visual Studio Code.
- Git.
- Docker Desktop (para execução em containers).

### 2. Clonar o repositório

```bash
git clone https://github.com/SEU-UTILIZADOR/Employee-Management-API.git
```

Entrar na pasta do projeto:

```bash
cd Employee-Management-API
```

### 3. Instalar os pacotes NuGet

O projeto utiliza os seguintes pacotes:

```bash
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.10

dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.10

dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.10

dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.10

dotnet add package Swashbuckle.AspNetCore --version 6.6.2
```

Estes pacotes já estão declarados no ficheiro `.csproj`, pelo que, normalmente, basta executar:

```bash
dotnet restore
```

### 4. Configurar a conexão com o SQL Server

Configura a connection string no `appsettings.json` ou através de User Secrets.

Exemplo:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FuncionarioWebAPI;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Ajusta os parâmetros de conexão conforme a tua instalação do SQL Server.

### 5. Executar as migrações

O projeto já contém a migração inicial `first-migration`.

Caso estejas a configurar a base de dados pela primeira vez e queiras aplicar as migrações manualmente, utiliza o Console do Gerenciador de Pacotes NuGet:

**Passo 1 — Criar uma migração (apenas se forem necessárias novas alterações ao modelo):**

```powershell
Add-Migration NomeDaMigracao
```

**Passo 2 — Aplicar as migrações:**

```powershell
Update-Database
```

Também podes utilizar o terminal:

```bash
dotnet ef database update
```

Nota: o `Program.cs` já contém a execução automática de `Database.MigrateAsync()` no arranque da aplicação.

### 6. Executar a aplicação

A partir da pasta que contém o ficheiro `.csproj`:

```bash
dotnet run
```

A API estará disponível na porta configurada pelo perfil de execução.

## Executar com Docker

A aplicação também pode ser executada através de containers Docker, utilizando Docker Compose para gerir a API e o SQL Server.

### 1. Criar o Dockerfile

O projeto já contém um Dockerfile baseado em imagens oficiais do .NET 8.

O ficheiro utiliza uma estratégia multi-stage build para compilar e publicar a aplicação, separando o ambiente de compilação do ambiente de execução.

### 2. Configurar as variáveis de ambiente

Na raiz do projeto, copia o ficheiro `.example.env` e cria um ficheiro chamado `.env`.

Exemplo:

```env
ASPNETCORE_ENVIRONMENT=Development

MSSQL_SA_PASSWORD=CHANGE_ME_STRONG_PASSWORD

ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=FuncionarioWebAPI;User Id=sa;Password=CHANGE_ME_STRONG_PASSWORD;Encrypt=True;TrustServerCertificate=True;
```

**Importante:** utiliza uma palavra-passe forte e mantém a mesma palavra-passe nas duas configurações de conexão.

O ficheiro `.env` não deve ser publicado no GitHub, pois contém credenciais de acesso.

### 3. Construir a imagem Docker

A partir do diretório onde se encontra o Dockerfile:

```powershell
docker build -t rosario/employee-management-api:latest .
```

### 4. Configurar o Docker Compose

O ficheiro `docker-compose.yml` define dois serviços principais:

**Employee Management API**
- Constrói a imagem da API.
- Disponibiliza as portas 8080 e 8081.
- Recebe as variáveis de ambiente.
- Aguarda que o SQL Server esteja saudável antes de iniciar.
- Utiliza uma rede Docker para comunicar com a base de dados.

**SQL Server**
- Utiliza a imagem oficial SQL Server 2022.
- Disponibiliza a porta 1433.
- Utiliza um volume persistente para armazenar os dados.
- Possui um healthcheck para verificar a disponibilidade do serviço.

### 5. Validar a configuração Docker Compose

No terminal PowerShell, na pasta onde está o `docker-compose.yml`, executa:

```powershell
docker compose config
```

Este comando verifica se a configuração e as variáveis de ambiente estão corretamente definidas.

### 6. Construir e iniciar os containers

```powershell
docker compose up --build -d
```

Este comando constrói as imagens necessárias e inicia os serviços em segundo plano.

### 7. Verificar os containers

```powershell
docker compose ps
```

Para consultar os logs da aplicação:

```powershell
docker compose logs -f employeemanagementapi
```

Para consultar os logs do SQL Server:

```powershell
docker compose logs -f sqlserver
```

### 8. Aceder ao Swagger

Depois de os containers iniciarem corretamente, acede através do navegador:

**http://localhost:8080/swagger**

O Swagger está configurado para ser disponibilizado apenas quando o ambiente ASP.NET Core está definido como `Development`.

### 9. Parar os containers

```powershell
docker compose down
```

Para eliminar também o volume persistente da base de dados:

```powershell
docker compose down -v
```

Atenção: o segundo comando elimina os dados armazenados no volume do SQL Server.

## Aplicação de migrações automáticas

Para facilitar a inicialização da aplicação em ambientes Docker, foi implementada a aplicação automática das migrações pendentes no `Program.cs`.

```csharp
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await dbContext.Database.MigrateAsync();
}
```

Desta forma, quando a API inicia, verifica e aplica as migrações pendentes na base de dados.

## Objetivo de aprendizagem

Este projeto foi desenvolvido com o objetivo de consolidar conhecimentos em desenvolvimento backend, aplicando conceitos e práticas relacionados com:

- Programação orientada a objetos com C#.
- Desenvolvimento de APIs REST com ASP.NET Core.
- Separação de responsabilidades através de Controllers, Services e Interfaces.
- Injeção de dependência.
- Mapeamento objeto-relacional com Entity Framework Core.
- Consultas e manipulação de dados com LINQ.
- Integração com SQL Server.
- Versionamento da estrutura da base de dados através de Migrations.
- Documentação e testes de endpoints com Swagger.
- Containerização e execução de aplicações com Docker.

## Autor

**Rosário de Cristo**

Desenvolvedor em evolução contínua, com interesse em desenvolvimento backend, tecnologias .NET, bases de dados relacionais e construção de soluções de software.

---

**Se este projeto foi útil ou interessante, deixa uma ⭐ no repositório!**