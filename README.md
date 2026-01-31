# EvertecTouristSpots

Aplicação Blazor para gerenciamento de pontos turísticos, desenvolvida com .NET 9 e MudBlazor.

## 📋 Sobre o Projeto

Este projeto é uma aplicação Blazor Web App com **render mode Auto**, que combina Server-Side Rendering (SSR) e WebAssembly (WASM) para oferecer a melhor experiência possível. A aplicação utiliza SQLite como banco de dados e possui uma API REST integrada para comunicação entre cliente e servidor.

## 🏗️ Arquitetura

O projeto é dividido em três partes:

- **EvertecTouristSpots** (Server): Projeto principal que hospeda a aplicação Blazor Server e a API REST
- **EvertecTouristSpots.Client**: Projeto Blazor WebAssembly para componentes interativos no cliente
- **EvertecTouristSpots.Shared**: Biblioteca compartilhada com modelos, DTOs e código comum

## 🛠️ Tecnologias Utilizadas

- **.NET 9.0**
- **Blazor Web App (Auto Render Mode)**
- **MudBlazor 8.x** - Biblioteca de componentes UI baseada em Material Design
- **Entity Framework Core 9.0**
- **SQLite** - Banco de dados
- **Minimal API** - Endpoints REST integrados no Program.cs

## 📦 Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Editor de código (Visual Studio 2022, VS Code, ou Rider)

## 🚀 Como Executar o Projeto

### 1. Clone o Repositório

```bash
git clone git@github.com:ademirferreira/EvertecTouristSpots.git
cd EvertecTouristSpots
```

### 2. Restaurar Dependências

```bash
dotnet restore
```

### 3. Executar a Aplicação

Navegue até o projeto server e execute:

```bash
cd EvertecTouristSpots/EvertecTouristSpots
dotnet run
```

A aplicação estará disponível em:
- HTTPS: `https://localhost:7156`
- HTTP: `http://localhost:5227` (porta padrão)

## 🗄️ Configuração do Banco de Dados

### Banco de Dados SQLite

A aplicação utiliza SQLite, um banco de dados leve baseado em arquivo. A string de conexão está configurada no arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=touristspots.db"
  }
}
```

### Inicialização Automática do Banco

O banco de dados é **criado automaticamente** na primeira execução da aplicação através do seguinte código no `Program.cs`:

```csharp
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}
```

#### O que este código faz?

1. **`app.Services.CreateScope()`**: Cria um escopo de serviços temporário e isolado
   - Necessário porque o `AppDbContext` é registrado como `Scoped` (uma instância por requisição)
   - Permite obter serviços scoped fora do contexto de uma requisição HTTP

2. **`scope.ServiceProvider.GetRequiredService<AppDbContext>()`**: Obtém uma instância do contexto do banco de dados do container de injeção de dependências

3. **`dbContext.Database.EnsureCreated()`**: 
   - Verifica se o banco de dados existe
   - Se não existir, cria o banco de dados e todas as tabelas baseado no modelo do Entity Framework
   - **Importante**: Este método NÃO aplica migrations, apenas cria o schema inicial
   - Ideal para desenvolvimento e protótipos

#### Vantagens e Considerações

✅ **Vantagens**:
- Zero configuração manual do banco
- Perfeito para desenvolvimento local
- Banco criado automaticamente ao iniciar a aplicação

⚠️ **Considerações**:
- `EnsureCreated()` não deve ser usado em produção com migrations
- Para ambientes de produção, prefira usar `Database.Migrate()`
- O arquivo `touristspots.db` será criado na pasta raiz do projeto server

### Localização do Arquivo do Banco

Após a primeira execução, o arquivo do banco de dados será criado em:
```
EvertecTouristSpots/EvertecTouristSpots/touristspots.db
```

### Gerenciar o Banco de Dados (Opcional)

Se você quiser visualizar ou editar o banco manualmente, pode usar ferramentas como:
- [DB Browser for SQLite](https://sqlitebrowser.org/)
- [SQLite Viewer (VS Code Extension)](https://marketplace.visualstudio.com/items?itemName=qwtel.sqlite-viewer)

Para resetar o banco de dados, basta deletar o arquivo `touristspots.db` e executar a aplicação novamente.

## 🔌 API REST Integrada

Apesar de ser um projeto Blazor com render mode Auto, a aplicação possui endpoints de API REST criados no `Program.cs` do projeto server usando Minimal APIs. Estes endpoints servem dados para o cliente WebAssembly e podem ser consumidos por outras aplicações.

### Endpoints Disponíveis

#### GET `/api/tourist-spots`
Retorna todos os pontos turísticos ordenados por data de criação (mais recentes primeiro).

**Resposta de sucesso (200)**:
```json
[
  {
    "name": "Cristo Redentor",
    "description": "Monumento icônico do Rio de Janeiro",
    "location": "Parque Nacional da Tijuca",
    "city": "Rio de Janeiro",
    "state": "RJ",
    "createdAt": "2026-01-30T20:00:00Z"
  }
]
```

#### POST `/api/tourist-spots`
Cria um novo ponto turístico.

**Body da requisição**:
```json
{
  "name": "Cristo Redentor",
  "description": "Monumento icônico do Rio de Janeiro",
  "location": "Parque Nacional da Tijuca",
  "city": "Rio de Janeiro",
  "state": "RJ"
}
```

**Resposta de sucesso (201)**:
```json
{
  "name": "Cristo Redentor",
  "description": "Monumento icônico do Rio de Janeiro",
  "location": "Parque Nacional da Tijuca",
  "city": "Rio de Janeiro",
  "state": "RJ",
  "createdAt": "2026-01-30T20:00:00Z"
}
```

**Resposta de erro (400)** - Validação:
```json
[
  "O campo Name é obrigatório",
  "O campo State deve ter exatamente 2 caracteres"
]
```

### Testar a API

Você pode testar os endpoints usando:

**PowerShell**:
```powershell
# GET - Listar pontos turísticos
Invoke-WebRequest -Uri "https://localhost:7156/api/tourist-spots" -Method GET

# POST - Criar novo ponto turístico
$body = @{
    name = "Cristo Redentor"
    description = "Monumento icônico"
    location = "Parque Nacional da Tijuca"
    city = "Rio de Janeiro"
    state = "RJ"
} | ConvertTo-Json

Invoke-WebRequest -Uri "https://localhost:7156/api/tourist-spots" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body
```

**cURL**:
```bash
# GET
curl https://localhost:7156/api/tourist-spots

# POST
curl -X POST https://localhost:7156/api/tourist-spots \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Cristo Redentor",
    "description": "Monumento icônico",
    "location": "Parque Nacional da Tijuca",
    "city": "Rio de Janeiro",
    "state": "RJ"
  }'
```

## 🏗️ Compilar para Produção

Para compilar a aplicação para publicação:

```bash
dotnet publish -c Release -o ./publish
```

Os arquivos compilados estarão na pasta `publish/`.

## 📂 Estrutura do Projeto

```
EvertecTouristSpots/
├── EvertecTouristSpots/                    # Projeto principal (Server)
│   ├── EvertecTouristSpots/
│   │   ├── Components/                     # Componentes Blazor Server
│   │   ├── Data/                          # Contexto do banco de dados
│   │   │   └── AppDbContext.cs
│   │   ├── Program.cs                     # Ponto de entrada e configuração da API
│   │   ├── appsettings.json              # Configurações da aplicação
│   │   └── touristspots.db               # Arquivo do banco SQLite (criado em runtime)
│   └── EvertecTouristSpots.Client/        # Projeto WebAssembly (Client)
│       └── Pages/                         # Páginas Blazor WebAssembly│    
└── EvertecTouristSpots.Shared/            # Projeto compartilhado
    ├── Entities/                          # Entidades do banco
    ├── Request/                           # DTOs de requisição
    ├── Response/                          # DTOs de resposta
    └── Mappings/                          # Extensões de mapeamento
```

## 🎯 Funcionalidades

- ✅ Listagem de pontos turísticos
- ✅ Cadastro de novos pontos turísticos
- ✅ Interface responsiva com MudBlazor
- ✅ API REST para integração
- ✅ Validação de dados
- ✅ Render mode Auto (SSR + WASM)


