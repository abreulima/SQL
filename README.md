# SQL e C#

O primeiro passo é instalar o **SQL Server**. Para acessar o banco, utilizamos uma **connection string**:

```text
Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=true;
```

Depois, criamos um novo banco de dados e evitamos utilizar o `master`:

```text
Server=localhost;Database=exemplos;Trusted_Connection=True;TrustServerCertificate=true;
```

Agora a conexão aponta diretamente para o banco `exemplos`.

## Criando a tabela

```sql
CREATE TABLE Products (
    Id INT NOT NULL IDENTITY(1, 1),
    [Name] NVARCHAR(256) NOT NULL,
    Price FLOAT NOT NULL
);
```

## Conectando com C#

No projeto C#, instalamos o pacote `Microsoft.Data.SqlClient`.

Depois, podemos abrir a conexão:

```csharp
using Microsoft.Data.SqlClient;

using SqlConnection connection = new SqlConnection(connectionString);
connection.Open();
```

Pronto! Conseguimos criar o banco, a tabela e conectar o C# ao SQL Server.

## Connection string

Evite deixar a connection string diretamente no código, principalmente se ela possuir usuário ou senha.

## Parâmetros SQL

Ao executar comandos SQL com valores externos, utilize **parâmetros** em vez de concatenar valores diretamente. 
Isso ajuda a evitar problemas e oferece proteção contra **SQL Injection**.
