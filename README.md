# Controle Pessoal de Receitas e Despesas

Este é um sistema de controle pessoal de receitas e despesas, desenvolvido para ajudar os usuários a manterem um acompanhamento preciso e organizado de suas finanças pessoais. O projeto é composto por uma aplicação frontend e uma API backend.

## Descrição do Projeto

O sistema permite ao usuário registrar suas receitas e despesas, categorizá-las e visualizar relatórios de forma simples e intuitiva. A aplicação tem como objetivo proporcionar um controle fácil e eficiente das finanças pessoais, oferecendo uma visão clara do saldo e do histórico de transações.

<img alt="sistema" src="https://github.com/joaovcara/ControlePessoal/blob/main/image/project/web-login.png?raw=true" height="auto"/>
<img alt="sistema" src="https://github.com/joaovcara/ControlePessoal/blob/main/image/project/web-dashboard.png?raw=true" height="auto"/>
<img alt="sistema" src="https://github.com/joaovcara/ControlePessoal/blob/main/image/project/web-categoria.png?raw=true" height="auto"/>
<img alt="sistema" src="https://github.com/joaovcara/ControlePessoal/blob/main/image/project/web-despesa.png?raw=true" height="auto"/>

### Funcionalidades principais:
- Registro de receitas e despesas.
- Visualização de registros por categorias.
- Geração de relatórios gráficos e tabelas.
- Acompanhamento do saldo e histórico de transações.
- Responsividade para uso em dispositivos móveis e desktop.

## Stacks
### Backend:
<img alt="CSharp" src="https://github.com/joaovcara/ControlePessoal/blob/main/image/project/csharp.png?raw=true" height="auto" width="100px"/>  **.NET 8.0**: Framework utilizado para criar a API RESTful.

<img alt="sql" src="https://github.com/joaovcara/ControlePessoal/blob/main/image/project/sql.png?raw=true" height="auto" width="100px"/>  **PostgreSQL**: Banco de dados utilizado para armazenar as informações do usuário, receitas e despesas. O schema é aplicado automaticamente pela API com DbUp.

### Frontend:
<img alt="react" src="https://github.com/joaovcara/ControlePessoal/blob/main/image/project/react.png?raw=true" height="auto" width="100px"/>  **React**: Biblioteca JavaScript para construir interfaces de usuário dinâmicas.

<img alt="antd" src="https://github.com/joaovcara/ControlePessoal/blob/main/image/project/antd.png?raw=true" height="auto" width="100px"/>  **Ant Design**: Biblioteca de componentes React para criar interfaces de usuário modernas e responsivas.

### Ferramentas e tecnologias adicionais:
- **Axios**: Para realizar requisições HTTP entre o frontend e o backend.
- **React Router**: Para navegação entre as diferentes páginas da aplicação.
- **Chart.js**: Biblioteca para exibição de gráficos de receitas e despesas.
- **Dapper**: Acesso a dados da API.
- **DbUp**: Migrations automáticas na inicialização da API.

## Como Executar o Projeto

### Pré-requisitos:
- .NET 8.0
- Node.js
- PostgreSQL 18, ou Docker para subir o banco com o `docker-compose.yml`

### Passos para execução:
1. Clone o repositório:
   ```bash
   git clone https://github.com/joaovcara/ControlePessoal.git
   ```
2. Suba o PostgreSQL. Com Docker, na raiz do projeto:
   ```bash
   docker compose up -d
   ```
   Se preferir uma instalação local do PostgreSQL, crie o banco `controlepessoal` ou deixe a API criá-lo na primeira execução. Ajuste a connection string se usuário, senha ou porta forem diferentes.
3. Confira a connection string em `api/Api/Config/appsettings.Development.json`:
   ```text
   Host=localhost;Port=5432;Database=controlepessoal;Username=postgres;Password=postgres;
   ```
4. Navegue até a pasta da API, restaure as dependências e execute:
   ```bash
   cd ControlePessoal/api/Api
   dotnet restore
   dotnet run
   ```
   Na inicialização, a API cria o banco se ele ainda não existir e aplica as migrations pendentes.
5. Navegue até a pasta do frontend:
   ```bash
   cd ../../client
   ```
6. Instale as dependências e execute a aplicação:
   ```bash
   npm install
   npm run dev
   ```
7. Acesse `http://localhost:5173/controlepessoal/`. No primeiro uso, cadastre um usuário. A senha inicial é o próprio nome de usuário.

A API de desenvolvimento fica em `https://localhost:7247`. O Swagger fica em `https://localhost:7247/swagger`.
