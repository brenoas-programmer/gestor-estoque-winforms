Gestor de Estoque

> Sistema desktop de gestão de estoque desenvolvido em C# Windows Forms, com arquitetura em camadas, autenticação segura e controle completo de movimentações.

//Sobre o Projeto

O Gestor de Estoque é um sistema desktop completo para gerenciamento de produtos e controle de estoque. O sistema permite cadastrar produtos, registrar entradas e saídas, monitorar produtos abaixo do estoque mínimo e rastrear todas as movimentações por usuário.

O projeto foi desenvolvido com foco em boas práticas de desenvolvimento, aplicando arquitetura em camadas (Models, Repositories e Services) para separação de responsabilidades, facilitando manutenção e escalabilidade.

//Funcionalidades

Autenticação segura com login e senha criptografada via BCrypt
Cadastro de Produtos — cadastrar, editar, buscar e excluir produtos
Gestão de Estoque — registrar entradas e saídas com transação no banco
Alerta de Estoque Mínimo — aviso visual piscante para produtos abaixo do mínimo
Histórico de Alterações — rastreamento completo de quem fez cada movimentação
Validações de negócio — campos obrigatórios, quantidade mínima, preço e mais

//Arquitetura em Camadas

Gestao_Empresa/
├── Models/                  # Entidades do sistema
│   ├── Produto.cs
│   ├── Usuario.cs
│   └── Movimentacao.cs
│
├── Repositories/            # Acesso ao banco de dados
│   ├── ProdutoRepository.cs
│   ├── UsuarioRepository.cs
│   └── MovimentacaoRepository.cs
│
├── Services/                # Regras de negócio
│   ├── ProdutoService.cs
│   ├── UsuarioService.cs
│   └── MovimentacaoService.cs
│
└── Views/                   # Telas (Windows Forms)
    ├── TelaLogin.cs
    ├── TelaInicio.cs
    ├── TelaCadProduto.cs
    ├── TelaGestao.cs
    └── TelaAlteracoes.cs


//Tecnologias Utilizadas

| Tecnologia | Versão | Uso |
|---|---|---|
| C# | .NET 6+ | Linguagem principal |
| Windows Forms | — | Interface gráfica desktop |
| MySQL | 8.0+ | Banco de dados relacional |
| MySql.Data | — | Conexão com o banco |
| BCrypt.Net | — | Criptografia de senhas |

//Banco de Dados

```sql
CREATE DATABASE empresa;
USE empresa;

CREATE TABLE usuario (
    id_user       INT AUTO_INCREMENT PRIMARY KEY,
    nome          VARCHAR(70)  NOT NULL,
    login         VARCHAR(70)  NOT NULL UNIQUE,
    senha         VARCHAR(255) NOT NULL,
    data_criacao  DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE produto (
    id_produto  INT AUTO_INCREMENT PRIMARY KEY,
    nome        VARCHAR(70)    NOT NULL,
    tipo        VARCHAR(70),
    quantidade  INT            NOT NULL,
    minimo      INT            NOT NULL,
    medida      VARCHAR(20),
    peso        VARCHAR(70)    NOT NULL,
    preco       DECIMAL(10,2)  NOT NULL
);

CREATE TABLE movimentacoes (
    id_mov               INT AUTO_INCREMENT PRIMARY KEY,
    id_produto           INT          NOT NULL,
    id_user              INT          NOT NULL,
    tipo_movimentacao    VARCHAR(8),
    quantidade           INT          NOT NULL,
    quantidade_anterior  INT          NOT NULL,
    data_movimentacao    DATETIME DEFAULT NOW(),
    FOREIGN KEY (id_produto) REFERENCES produto(id_produto),
    FOREIGN KEY (id_user)    REFERENCES usuario(id_user)
);


//Como Rodar o Projeto

### Pré-requisitos

- [Visual Studio 2022](https://visualstudio.microsoft.com/) com suporte a Windows Forms
- [MySQL 8.0+](https://dev.mysql.com/downloads/)
- [.NET 6 SDK](https://dotnet.microsoft.com/download) ou superior

//Passo a passo

##1. Clone o repositório
```bash
git clone https://github.com/brenoas-programmer/gestor-estoque-winforms.git
cd gestor-estoque-winforms
```

##2. Crie o banco de dados

Abra o MySQL e execute o script SQL acima para criar o banco `empresa` e as tabelas.

##3. Configure a string de conexão

Abra o arquivo `Conexao.cs` e ajuste com seus dados do MySQL:
```csharp
public static string Bd = "server=localhost;database=empresa;uid=root;pwd=SUA_SENHA;";
```

##4. Restaure os pacotes NuGet

No Visual Studio: `Tools → NuGet Package Manager → Restore NuGet Packages`

##5. Execute o projeto

Pressione F5 ou clique em Start no Visual Studio.

Telas do Sistema

| Tela | Descrição |
|---   |---|
|  Login  | Autenticação com usuário e senha |
|  Início  | Listagem geral de todos os produtos |
|  Cadastro de Produtos  | Cadastrar, editar, buscar e excluir produtos |
|  Gestão de Estoque  | Registrar entradas e saídas com alerta de mínimo |
|  Histórico de Alterações  | Rastrear movimentações por nome de usuário |

//Segurança

- Senhas armazenadas com hash  BCrypt  — nunca em texto puro
- Transações no banco para garantir consistência nas movimentações
- Validações tanto na camada de Service quanto na interface

//Padrões e Boas Práticas

- Arquitetura em 3 camadas (Models / Repositories / Services)
- String de conexão centralizada em `Conexao.cs`
- Validações de negócio isoladas nos Services
- Uso de transações MySQL para operações críticas
- Confirmação antes de excluir registros
- Separação entre lógica de negócio e interface gráfica

----Autor----

Desenvolvido por  brenoas-programmer 

[![GitHub](https://img.shields.io/badge/GitHub-brenoas--programmer-181717?style=flat&logo=github)](https://github.com/brenoas-programmer)


> Este projeto faz parte do meu portfólio de desenvolvimento.
