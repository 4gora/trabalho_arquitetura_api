# API de Gestão de Empresas e Funcionários

## Descrição

API REST desenvolvida em C# com ASP.NET Core Web API para gerenciar cadastro, consulta, atualização e exclusão de informações sobre **empresas** e **funcionários**. O projeto segue padrões de arquitetura em camadas (MVC/DDD), utiliza Entity Framework Core como ORM e MySQL como banco de dados persistente.

## Pré-requisitos

Antes de iniciar, certifique-se de ter instalado:

- **.NET SDK 9.0** ou superior  
  - [Download](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)  
  - Verificar instalação: `dotnet --version`

- **Docker e Docker Compose**  
  - [Download Docker Desktop](https://www.docker.com/products/docker-desktop)  
  - Verificar instalação: `docker --version`

- **Git** (opcional, para clonar o repositório)  
  - [Download](https://git-scm.com/)

- **DBeaver ou cliente MySQL** (opcional, para visualizar dados no banco)

## Instalação e Configuração

### 1. Clonar o repositório

```bash
git clone https://github.com/4gora/trabalho_arquitetura_api
cd trabalho_arquitetura_api
```

### 2. Subir o container MySQL

Execute o comando a seguir para criar e iniciar um container MySQL com os dados pré-configurados:

```bash
docker volume create trabalho_api_mysql

docker run -d -p 3306:3306 \
  -e MYSQL_ROOT_PASSWORD=12345678 \
  -e MYSQL_DATABASE=trabalho_api_db \
  -v trabalho_api_mysql:/var/lib/mysql \
  --name trabalho_api_mysql \
  mysql
```

**Parâmetros:**
- `-p 3306:3306`: define a porta 3306 do container e da a máquina. 
- `-e MYSQL_ROOT_PASSWORD=12345678`: define a senha do usuário root
- `-e MYSQL_DATABASE=trabalho_api_db`: cria o banco automaticamente
- `-v trabalho_api_mysql:/var/lib/mysql`: persiste dados em um volume nomeado
- `--name trabalho_api_mysql`: nome do container para referência futura

**Verificar se o container está rodando:**

```bash
docker ps
```
Ou 
```bash
docker ps -a
```

Procure por `trabalho_api_mysql` com STATUS "Up …".

### 3. Restaurar pacotes NuGet

Na pasta do projeto (onde está o `.csproj`):

```bash
cd trabalho_api
dotnet restore
```

### 4. Aplicar migrations e criar o schema do banco

Com o container MySQL rodando:

```bash
dotnet ef database update
```

Este comando cria automaticamente as tabelas `Empresas` e `Funcionarios` no banco `trabalho_api_db`.

### 5. Executar a API

```bash
dotnet run
```

A aplicação iniciará e exibirá no console:

```text
Now listening on: http://localhost:5033
```

(A porta pode variar; observe a saída do terminal.)

## Uso da API

### Acessar o Swagger

Abra no navegador:

```text
http://localhost:5033/swagger
```

O Swagger fornece uma interface interativa para testar todos os endpoints.

### Endpoints Principais

#### Empresas

- **GET** `/api/empresas` - Listar todas as empresas
- **GET** `/api/empresas/{id}` - Obter uma empresa específica
- **POST** `/api/empresas` - Criar uma nova empresa
- **PUT** `/api/empresas/{id}` - Atualizar uma empresa existente
- **DELETE** `/api/empresas/{id}` - Deletar uma empresa

**Exemplo de requisição POST:**

```json
{
  "nome": "Centro Universitário Internacional UNINTER",
  "cnpj": "12.345.678/0001-99",
  "endereco": "Rua das Flores, 123",
  "ativa": true
}
```

#### Funcionários

- **GET** `/api/funcionarios` - Listar todos os funcionários
- **GET** `/api/funcionarios/{id}` - Obter um funcionário específico
- **POST** `/api/funcionarios` - Criar um novo funcionário
- **PUT** `/api/funcionarios/{id}` - Atualizar um funcionário existente
- **DELETE** `/api/funcionarios/{id}` - Deletar um funcionário

**Exemplo de requisição POST:**

```json
{
  "nome": "João Silva",
  "cpf": "123.456.789-00",
  "cargo": "Desenvolvedor",
  "salario": 5000.00,
  "empresaId": 1
}
```

**Observação:** O campo `empresaId` deve apontar para uma empresa que existe no banco.

## Estrutura do Projeto

```
trabalho_api/
├── trabalho_api/
│   ├── Controllers/
│   │   ├── EmpresasController.cs
│   │   └── FuncionariosController.cs
│   ├── Models/
│   │   ├── Empresa.cs
│   │   └── Funcionario.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Migrations/
│   │   └── [arquivos de migration automáticos]
│   ├── Program.cs
│   ├── appsettings.json
│   ├── trabalho_api.csproj
│   └── NuGet.Config
├── README.md
└── [outros arquivos]
```

## Tecnologias Utilizadas

| Componente | Tecnologia | Versão |
|-----------|-----------|---------|
| Linguagem | C# | .NET 9 |
| Framework | ASP.NET Core Web API | 9.0.0 |
| ORM | Entity Framework Core | 9.0.0 |
| Banco de Dados | MySQL | Latest (Docker) |
| Documentação | Swagger/Swashbuckle | 6.6.2 |
| Containerização | Docker | Latest |

## Padrões de Desenvolvimento

- **Arquitetura em Camadas**: Separação clara entre Models, Controllers e Data.
- **MVC/DDD**: Controllers lidam com requisições, Models definem entidades e relacionamentos, DbContext gerencia persistência.
- **REST**: Endpoints seguem convenções HTTP (GET, POST, PUT, DELETE).
- **Data Annotations**: Validação de dados usando atributos (`[Required]`, `[StringLength]`, `[Range]`).
- **Tratamento de Erros**: Mensagens claras em respostas 400, 404 e 500.

## Solução de Problemas

### Erro: "Table 'trabalho_api_db.Empresas' doesn't exist"

**Causa:** As migrations não foram aplicadas ao banco.

**Solução:**
```bash
dotnet ef database update
```

### Erro: "Unable to connect to any of the specified MySQL hosts"

**Causa:** O container MySQL não está rodando ou a connection string está incorreta.

**Verificação:**
```bash
docker ps | grep trabalho_api_mysql
```

Se não aparecer, suba o container novamente com o comando listado em "Subir o container MySQL".

### Erro: "dotnet-ef not found"

**Causa:** A ferramenta global do dotnet-ef não está no PATH (Linux/Mac).

**Solução (Linux/Mac):**
```bash
export PATH="$PATH:$HOME/.dotnet/tools"
source ~/.bashrc  # ou ~/.zshrc se usar zsh
dotnet ef --version
```

---

**Data:** Dezembro de 2025  
**Versão:** 1.0