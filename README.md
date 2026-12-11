# Academia

# Sobre o projeto

Academia é uma aplicação web desenvolvida para auxiliar no gerenciamento de uma academia, centralizando o controle de alunos e fichas de treino em uma única plataforma.

O sistema permite que personais gerenciem as fichas de treino de seus alunos, organizando os dias de treinamento e os exercícios correspondentes. Também possui controle de acesso para garantir que cada personal visualize apenas as informações dos alunos vinculados ao seu perfil.

## Funcionalidades

- Cadastro e autenticação de usuários.
- Gerenciamento de alunos.
- Cadastro e gerenciamento de fichas de treino.
- Organização dos dias de treino.
- Cadastro e gerenciamento de exercícios.
- Visualização dos detalhes das fichas de treino.
- Controle de acesso às informações conforme o vínculo entre personal e aluno.

## Vídeo de Demonstração

https://drive.google.com/file/d/17dT6hJQ-93XDb4TGVsFW2TcJkt2k3u24/view?usp=sharing

## Layout

### Tela inicial

<img width="1918" height="967" alt="Screenshot 2026-12-10 201517" src="https://github.com/user-attachments/assets/37bb04a3-0704-4535-8433-8b758b5e911d" />


### Gerenciamento de alunos

<img width="1920" height="974" alt="Screenshot 2026-12-10 201622" src="https://github.com/user-attachments/assets/8ed9547d-e2f1-4ff6-b425-372b83f88392" />


### Fichas de treino

<img width="1916" height="966" alt="Screenshot 2026-12-10 201047" src="https://github.com/user-attachments/assets/6efe5bda-a61b-4b1c-a237-2b243f3657e9" />


### Detalhes da ficha de treino

<img width="1920" height="970" alt="details" src="https://github.com/user-attachments/assets/a59ed9fb-d19c-450a-b51b-4f151e4ac90e" />


# Tecnologias utilizadas

## Back end

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- ASP.NET Core Identity
- SQL Server

## Front end

- HTML
- CSS
- JavaScript
- Bootstrap
- Razor Views

## Banco de dados

- Microsoft SQL Server
- Entity Framework Core Migrations

# Como executar o projeto

## Pré-requisitos

- .NET 8 SDK
- Visual Studio 2022 ou superior
- SQL Server
- Git

## Back end

**1. Clonar o repositório**

```bash
git clone https://github.com/ProjetoFinalSenai/Academia
```

**2. Entrar na pasta do projeto**

```bash
cd Academia
```

**3. Configurar a conexão com o banco de dados**

Configure a variável de ambiente `ConnectionStrings__DefaultConnection` com a connection string do SQL Server.

**4. Restaurar as dependências**

```bash
dotnet restore
```

**5. Aplicar as migrations**

Se o projeto possuir mais de um DbContext, execute as migrations de cada contexto separadamente:

```bash
dotnet ef database update --context ApplicationDbContext
dotnet ef database update --context AcademiaContext
```

**6. Executar o projeto**

```bash
dotnet run
```


Não compartilhe senhas, tokens ou credenciais no repositório.

# Autor

Desenvolvido como projeto acadêmico.
