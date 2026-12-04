# PaperPro – Sistema de Gerenciamento de Papelaria

## 1. Apresentação do projeto

O PaperPro é um sistema desktop desenvolvido para auxiliar no gerenciamento de uma papelaria. Seu objetivo é facilitar o controle de clientes, produtos, categorias, fornecedores, estoque, vendas e compras.

O sistema foi desenvolvido utilizando C# com Windows Forms e banco de dados MySQL, aplicando conceitos de Programação Orientada a Objetos, organização em camadas e operações integradas ao banco de dados.

## 2. Objetivos

- Organizar o cadastro de clientes, produtos, categorias e fornecedores.
- Controlar as quantidades disponíveis no estoque.
- Registrar entradas e saídas de produtos.
- Realizar vendas com cálculo automático dos valores.
- Registrar pedidos de compra e recebimentos.
- Consultar relatórios e informações gerenciais.
- Centralizar as principais operações de uma papelaria em um único sistema.

## 3. Tecnologias utilizadas

| Tecnologia | Utilização |
|---|---|
| C# | Linguagem de programação |
| Windows Forms | Desenvolvimento da interface desktop |
| .NET 10 | Plataforma de desenvolvimento |
| MySQL | Banco de dados relacional |
| MySqlConnector | Comunicação entre C# e MySQL |
| Visual Studio | Ambiente de desenvolvimento |
| MySQL Workbench | Administração e modelagem do banco |

## 4. Funcionalidades implementadas

### 4.1 Login
- Acesso ao sistema por meio de e-mail e senha.
- Validação das credenciais no banco de dados.

### 4.2 Clientes
- Cadastrar clientes.
- Consultar registros.
- Atualizar informações.
- Excluir ou desativar cadastros.

### 4.3 Produtos
- Cadastrar produtos.
- Informar categoria, código de barras e preços.
- Consultar produtos cadastrados.
- Atualizar e desativar produtos.

### 4.4 Categorias
- Cadastrar categorias.
- Consultar, atualizar e desativar categorias.

### 4.5 Fornecedores
- Cadastrar fornecedores.
- Consultar e atualizar informações.
- Desativar registros.

### 4.6 Controle de estoque
- Consultar quantidade disponível de cada produto.
- Registrar entradas e saídas.
- Impedir movimentações que deixem o estoque negativo.
- Registrar o histórico das movimentações.
- Identificar produtos com estoque baixo.

### 4.7 Vendas
- Selecionar clientes e produtos.
- Adicionar produtos ao carrinho.
- Informar quantidades e descontos.
- Calcular automaticamente o total.
- Registrar a venda.
- Atualizar o estoque automaticamente após a conclusão.

### 4.8 Compras
- Selecionar fornecedores.
- Adicionar produtos aos pedidos.
- Calcular o valor total da compra.
- Consultar pedidos registrados.
- Registrar o recebimento de pedidos.
- Atualizar o estoque após o recebimento.

### 4.9 Relatórios
- Consultar quantidade de vendas.
- Visualizar o valor total vendido.
- Consultar vendas realizadas no dia.
- Identificar produtos com estoque baixo.
- Consultar histórico de vendas e compras.
- Visualizar os produtos mais vendidos.

## 5. Estrutura do projeto

O projeto foi organizado em pastas para facilitar a manutenção e separar as responsabilidades.

- **Models:** classes que representam os dados e objetos do sistema.
- **DAO:** classes responsáveis pelas operações de acesso ao banco de dados.
- **Forms:** telas e interfaces do Windows Forms.
- **Database:** configuração e conexão com o banco de dados.

### Organização das responsabilidades

- Forms: recebem as informações do usuário e apresentam os resultados.
- DAO: executam consultas, cadastros, atualizações e exclusões no banco.
- Database: centraliza a configuração de conexão com o MySQL.
- Models: representam os dados utilizados pelas funcionalidades.

## 6. Banco de dados

O banco de dados utilizado possui o nome `paperpro` e contém 14 tabelas:

1. `usuarios`
2. `clientes`
3. `categorias`
4. `produtos`
5. `fornecedores`
6. `fornecedor_produto`
7. `estoque`
8. `vendas`
9. `itens_venda`
10. `pedidos_compra`
11. `itens_pedido_compra`
12. `movimentacoes_estoque`
13. `promocoes`
14. `promocao_produto`

### Relacionamentos

O modelo possui relacionamentos entre clientes, usuários, produtos, categorias, fornecedores, vendas, compras e promoções.

Foram utilizadas tabelas associativas para representar relacionamentos muitos para muitos:

- `fornecedor_produto`: relaciona fornecedores e produtos.
- `itens_venda`: relaciona vendas e produtos.
- `itens_pedido_compra`: relaciona pedidos de compra e produtos.
- `promocao_produto`: relaciona promoções e produtos.

As tabelas utilizam chaves primárias e estrangeiras para manter a integridade dos dados.

### Documentação da modelagem

Os documentos de modelagem do banco de dados estão disponíveis no repositório:

- `MER_PaperPro.pdf`: Modelo Entidade-Relacionamento, com entidades, relacionamentos e cardinalidades.
- `Modelo_Fisico_PaperPro.pdf`: Modelo físico, apresentando tabelas, atributos, tipos de dados e chaves primárias e estrangeiras.
- `PaperPro_Modelagem.mwb`: Arquivo editável da modelagem no MySQL Workbench.

## 7. Regras de negócio

- Um produto pertence a uma categoria.
- Um produto possui um registro de estoque.
- Uma venda pode possuir vários produtos.
- Um pedido de compra pode possuir vários produtos.
- Uma venda finalizada reduz automaticamente o estoque.
- O recebimento de uma compra aumenta automaticamente o estoque.
- Toda movimentação de estoque registra a quantidade anterior e posterior.
- O sistema impede saídas de produtos em quantidade superior ao estoque disponível.
- Os valores das vendas e compras são calculados com base nos itens registrados.

## 8. Como instalar e executar

### Requisitos

- Windows.
- Visual Studio com suporte a Windows Forms e .NET 10.
- MySQL Server.
- MySQL Workbench.

### Configuração do banco

1. Abra o MySQL Workbench.
2. Conecte-se ao servidor MySQL.
3. Abra o arquivo `paperpro.sql`, disponível na raiz deste repositório.
4. Execute o script SQL.
5. Confirme a criação do banco `paperpro` e de suas tabelas.

### Configuração da conexão

No arquivo `Database/Conexao.cs`, configure os dados de acesso ao MySQL:

- Servidor: localhost
- Porta: 3306
- Banco: paperpro
- Usuário: seu usuário MySQL
- Senha: sua senha MySQL

Não publique senhas reais ou credenciais pessoais no GitHub.

### Execução

1. Abra a solução do PaperPro no Visual Studio.
2. Aguarde a restauração dos pacotes NuGet.
3. Confira a configuração da conexão com o banco.
4. Compile o projeto utilizando **Build → Build Solution**.
5. Execute o projeto pelo Visual Studio.

## 9. Acesso de demonstração

Para facilitar a avaliação acadêmica, foi disponibilizada uma conta administrativa de demonstração:

- **E-mail:** admin@paperpro.com
- **Senha:** 123456

Essas credenciais são destinadas exclusivamente à demonstração do projeto.

## 10. Segurança e organização

O sistema utiliza consultas parametrizadas para reduzir riscos de injeção de SQL. Operações importantes, como vendas, movimentações de estoque e recebimento de compras, utilizam transações para manter a consistência dos dados.

As credenciais de acesso devem ser protegidas. A implementação atual de autenticação utiliza a estrutura de usuários do banco e deve receber melhorias de segurança, incluindo armazenamento de senhas com hash, antes de ser utilizada em produção.

## 11. Considerações finais

O desenvolvimento do PaperPro permitiu aplicar conhecimentos de programação orientada a objetos, desenvolvimento de interfaces gráficas, banco de dados relacionais e integração entre aplicação e banco de dados.

O projeto reúne funcionalidades importantes para o gerenciamento de uma papelaria, oferecendo uma solução organizada para controle de cadastros, estoque, vendas, compras e relatórios.

## 12. Integrantes

**Instituição:** UNINOVE – Universidade Nove de Julho  
**Curso:** Ciência da Computação  
**Projeto:** PaperPro – Sistema de Gerenciamento de Papelaria

**Integrantes do grupo:**

- Matheus da Silva Dantas – 924119885
- Brunno Oliveira Siqueira – 924116941
- João Pedro da Silva – 924118210
- Cleber Mendes de Freitas – 924113048
- Kevin Alexei Costa Fonseca – 924106023

## 13. Repositório

Projeto desenvolvido para fins acadêmicos.
