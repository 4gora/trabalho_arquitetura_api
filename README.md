# API de Gestão de Empresas e Funcionários

## Descrição

API REST desenvolvida em C# com ASP.NET Core Web API para gerenciar cadastro, consulta, atualização e exclusão de informações sobre **empresas** e **funcionários**.

## Pré-requisitos

- **.NET SDK 8.0** ou superior  

- **Docker**  
- **Git** - [Link do repositório](https://github.com/4gora/trabalho_arquitetura_api)

- **DBeaver ou MySQL Workbench** (opcional, para visualizar dados no banco)

## Instalação e Configuração

### 1. Clonar o repositório

```bash
git clone https://github.com/4gora/trabalho_arquitetura_api
cd trabalho_arquitetura_api
```

### 2. Subir o container MySQL

O comando a seguir é usado para criar e iniciar o container Docker:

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

O Container a ser iniciado é o seguinte:
```
trabalho_api_mysql
```

### 3. Restaurar pacotes NuGet

Na pasta do projeto (onde está o `.csproj`):

```bash
cd trabalho_api
dotnet restore
```

### 4. Aplicar migrations e criar o banco de dados

Com o container MySQL rodando:

```bash
dotnet ef database update
```

Este comando cria automaticamente as tabelas `Empresas` e `Funcionarios` no banco `trabalho_api_db`.

### 5. Executar a API

```bash
dotnet run
```

A aplicação iniciará e exibirá no console a porta para acessar o Swagger UI.

**A porta pode variar, mas geralmente é a `5033`.**


## Uso da API

### Acessar o Swagger

Abra no navegador o local informado no console para acessar a interface do Swagger:

```text
http://localhost:5033/swagger
```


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
  "cnpj": "00000000000",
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

## Solução de Problemas

#### Possíveis soluções de alguns erros que tive durante o desenvolvimento:

### Erro: "Table 'trabalho_api_db.Empresas' doesn't exist"

**Causa:** As migrations não foram aplicadas ao banco.

**Solução:**
```bash
dotnet ef database update
```

### Erro: "Unable to connect to any of the specified MySQL hosts"

**Causa:** O container MySQL não foi iniciado ou a connection string está incorreta.

**Verificação:**
```bash
docker ps | grep trabalho_api_mysql
```

Se não aparecer, tente subir o container novamente com o comando listado em "Subir o container MySQL".

### Erro: "dotnet-ef not found"

**Causa:** A ferramenta global do dotnet-ef não está no PATH (Linux/Mac).

**Solução (Linux/Mac):**
```bash
export PATH="$PATH:$HOME/.dotnet/tools"
source ~/.bashrc
dotnet ef --version
```