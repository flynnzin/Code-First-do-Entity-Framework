# Student Entity Framework App

Este é um projeto de aplicação console simples utilizando **Entity Framework Core** com a abordagem **Code-First**.

O objetivo deste projeto é demonstrar a criação automática de um banco de dados e a inserção de registros baseados em classes C#.

## 📋 Requisitos

* .NET SDK (6.0 ou superior)
* Visual Studio ou VS Code
* SQL Server LocalDB (Padrão na instalação do Visual Studio)

## 🚀 Tecnologias Utilizadas

* C#
* Entity Framework Core
* SQL Server

## ⚙️ Como executar

1.  Clone este repositório.
2.  Abra o terminal na pasta do projeto.
3.  Restaure os pacotes NuGet:
    ```bash
    dotnet restore
    ```
4.  Execute a aplicação:
    ```bash
    dotnet run
    ```

## 📝 O que o código faz

1.  Define uma classe de modelo `Student`.
2.  Configura um `DbContext` para se conectar a um banco de dados local.
3.  Verifica se o banco de dados existe (e o cria automaticamente se não existir - Code First).
4.  Adiciona um novo objeto `Student` ao banco de dados e salva as alterações.

---
*Projeto desenvolvido para fins acadêmicos.*