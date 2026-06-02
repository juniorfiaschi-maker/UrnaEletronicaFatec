## 🔐 Acesso padrão

| Usuário | Senha |
|---------|-------|
| admin   | 1234  |

## 🗂️ Estrutura do projeto

# 🗳️ Urna Eletrônica — FATEC

Sistema de votação eletrônica desenvolvido em ASP.NET Core MVC com banco de dados SQLite.

## 🚀 Tecnologias

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core
- SQLite
- C#

## 📋 Funcionalidades

- Login de mesário
- Cadastro de mesários
- Cadastro de candidatos (Vereador, Prefeito, Governador)
- Cadastro de eleitores
- Votação com identificação por CPF
- Contagem de votos brancos e nulos por cargo
- Apuração dos resultados em tempo real
- Reinicialização da votação

## ⚙️ Como executar

**1. Clone ou extraia o projeto**

**2. Entre na pasta do projeto**
```bash
cd UrnaEletronicaFatec
```

**3. Restaure os pacotes**
```bash
dotnet restore
```

**4. Crie e atualize o banco de dados**
```bash
dotnet ef migrations add Inicial
dotnet ef database update
```

**5. Execute o projeto**
```bash
dotnet run
```

**6. Acesse no navegador**