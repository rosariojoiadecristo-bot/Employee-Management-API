# Employee-Management-API
Uma API REST desenvolvida com C# e ASP.NET Core para gerenciamento de funcionários, utilizando SQL Server e Entity Framework Core.

## Tecnologias
- C#
- ASP.NET Core 8
- Entity Framework Core
- SQL Server
- LINQ
- Swagger / OpenAPI

## Funcionalidades
- CRUD de funcionários.
- Gestão de departamentos.
- Gestão de turnos.
- Controlo do estado dos funcionários.
- Registo de datas de criação e atualização.

## Objetivo de aprendizagem
Aplicar conceitos de desenvolvimento backend, arquitetura de APIs REST, integração com bases de dados relacionais e boas práticas de desenvolvimento de software.

Fotos do Swaggwer
![alt text](image.png)
![alt text](image-1.png)

Passos para executar o projeto:
Instalar os seguintes pacotes no Gerenciador de pacotes NuGet:
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.Design
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools

No terminal do Console do Gerenciador de Pacote, executar o migration:
passo 1:
migration first-migratio

passo 2:
update-database

Criar o Dokerfile com o seguinte conteudo:
Dokerfile:
# Acesse https://aka.ms/customizecontainer para saber como personalizar seu contêiner de depuração e como o Visual Studio usa este Dockerfile para criar suas imagens para uma depuração mais rápida.

# Esta fase é usada durante a execução no VS no modo rápido (Padrão para a configuração de Depuração)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Employee Management API.csproj","."]
RUN dotnet restore "Employee Management API.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "Employee Management API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Employee Management API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Employee Management API.dll"]

A partir do terminal PowerShell, executar o seguinte comando no diretorio onde esta o Dokerfile:
Primeiro comando: docker build -t rosario/adicionarnomedocontainer:latest .

Agora criar o docker-compose:
services:
  employeemanagementapi:
    build:
      context: "./WebAPI_Video"
      dockerfile: Dockerfile
    ports:
      - "8080:8080"
      - "8081:8081"
    depends_on:
      sqlserver:
        condition: service_healthy
    env_file:
      - .env
    environment:
      ASPNETCORE_ENVIRONMENT: "${ASPNETCORE_ENVIRONMENT:-Development}"
      ConnectionStrings__DefaultConnection: "${ConnectionStrings__DefaultConnection}"
    networks:
      - funcionarios_network
    restart: on-failure

  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      MSSQL_SA_PASSWORD: "${MSSQL_SA_PASSWORD}"
      ACCEPT_EULA: "Y"
    ports:
      - "1433:1433"
    volumes:
      - funcionarios_sqlvolume:/var/opt/mssql
    networks:
      - funcionarios_network
    healthcheck:
      test: ["CMD-SHELL", "/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"$$MSSQL_SA_PASSWORD\" -C -Q 'SELECT 1' || exit 1"]
      interval: 10s
      timeout: 5s
      retries: 10
      start_period: 15s

networks:
  funcionarios_network:

volumes:
  funcionarios_sqlvolume:

//Para aplicar as migrations automaticamente quando a API arranca no Program.cs, basta criar um escopo de injeção de dependência (CreateScope) logo após var app = builder.Build();, obter o ApplicationDbContext e chamar Database.MigrateAsync() (ou Migrate()).
// Aplica migrations pendentes automaticamente ao iniciar
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}

Depois rodar os seguintes comandos no terminal PowerShell, onde esta o ficheiro docker-compose:

rodar este comando para ativar o .env: docker compose config

Passo 2:
digitar o comando no terminal -> docker-compose up --build

Passo 3:
Verificar se o container esta rodando: docker compose ps

Testar o Swagger no browser:
Acede a http://localhost:8080/swagger (em Development, o Swagger fica ativo).