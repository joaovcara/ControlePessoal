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
- PostgreSQL 18, ou Docker para subir o banco com o `docker-compose.dev.yml`

### Passos para execução:
1. Clone o repositório:
   ```bash
   git clone https://github.com/joaovcara/ControlePessoal.git
   ```
2. Suba o PostgreSQL. Com Docker, na raiz do projeto:
   ```bash
   docker compose -f docker-compose.dev.yml up -d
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
6. Copie o exemplo de ambiente, se ainda não existir `client/.env`:
   ```bash
   copy .env.example .env
   ```
7. Instale as dependências e execute a aplicação:
   ```bash
   npm install
   npm run dev
   ```
8. Acesse `http://localhost:5173/controlepessoal/`. No primeiro uso, cadastre um usuário. A senha inicial é o próprio nome de usuário.

A API de desenvolvimento fica em `https://localhost:7247`. O Swagger fica em `https://localhost:7247/swagger`.

## Produção (Docker)

Em produção, **ControlePessoal.API** e **ControlePessoal.Web** rodam em Docker. Nginx, HTTPS e PostgreSQL ficam no Ubuntu, fora deste compose.

```text
Navegador
  -> https://srv-web.ddns.net/controlepessoal/
  -> Nginx
       /controlepessoal/      -> 127.0.0.1:8082
       /controlepessoal/api/  -> 127.0.0.1:3003
  -> PostgreSQL no host
```

As portas `8082` e `3003` são candidatas. Confirme com `sudo ss -lntup` antes de gravá-las no compose e no Nginx. MeuClubePro já usa `8080`/`3002` e BabyList usa `8081`/`3001`.

### Pré-requisitos no servidor

- Docker e Docker Compose
- Rede Docker `apps-network`
- Reverse proxy Nginx no host
- PostgreSQL no host
- Arquivo `api/.env.production` (não versionado)

Exemplo de `api/.env.production`:

```env
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:5000
ConnectionStrings__DefaultConnection=Host=host.docker.internal;Port=5432;Database=controlepessoal;Username=usuario;Password=senha;
JwtSettings__SecretKey=<segredo longo e exclusivo>
JwtSettings__Issuer=Sistema_Web
JwtSettings__Audience=Api_Sistema_Web
JwtSettings__ExpirationInMinutes=30
SendGrid__ApiKey=<chave>
SwaggerSettings__Enable=false
```

Use `host.docker.internal` quando o Postgres estiver no mesmo host do Docker.

O frontend de produção usa:

```text
VITE_APP_BASE_PATH=/controlepessoal/
VITE_API_URL=/controlepessoal/api
```

Esses valores entram no build da imagem web.

### Procedimento no servidor

Não execute estes passos a partir do ambiente de desenvolvimento Windows. Eles descrevem a publicação no Ubuntu.

1. Confirme as portas livres:
   ```bash
   sudo ss -lntup
   ```
2. Prepare o diretório e clone o repositório:
   ```bash
   sudo mkdir -p /opt/apps/ControlePessoal
   sudo chown -R joao:joao /opt/apps/ControlePessoal
   ```
3. Crie o banco `controlepessoal` e uma role dedicada no PostgreSQL do host. Não reutilize o banco `meuclubepro`.
4. Confira `pg_hba.conf` para a rede `172.18.0.0/16`. Dentro do container, o host do banco é `host.docker.internal` ou `172.18.0.1`.
5. Crie `api/.env.production` somente no servidor, a partir de `api/.env.example`.
6. Suba os containers:
   ```bash
   cd /opt/apps/ControlePessoal
   sudo docker compose config
   sudo docker compose up -d --build
   sudo docker compose ps
   curl -fsS http://127.0.0.1:3003/api/health
   curl -fsS http://127.0.0.1:8082/version.json
   ```
7. No `server` HTTPS existente de `srv-web.ddns.net`, adicione as locations. A da API deve preservar o prefixo `/api`, porque a API .NET responde em `/api/...`:

```nginx
location /controlepessoal/api/ {
    proxy_pass http://127.0.0.1:3003/api/;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
}

location /controlepessoal/ {
    proxy_pass http://127.0.0.1:8082/;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
}
```

   Redirecione `/controlepessoal` para `/controlepessoal/`.
8. Valide e recarregue o Nginx:
   ```bash
   sudo nginx -t
   sudo systemctl reload nginx
   ```
9. Configure backup próprio do banco `controlepessoal`. A rotina atual cobre só `/var/backups/meuclubepro` e o prefixo R2 `MeuClubePro/`.

O workflow `.github/workflows/deploy.yml` segue o padrão self-hosted do MeuClubePro. Antes de depender dele, confirme no servidor como o runner executa o Docker e cadastre o runner neste repositório.

### Validar

```bash
curl -I https://srv-web.ddns.net/controlepessoal/
curl -fsS https://srv-web.ddns.net/controlepessoal/api/health
```

Confirme no navegador:

- A página de login abre em `/controlepessoal/`.
- CSS, JavaScript e imagens carregam sob `/controlepessoal/`.
- Atualizar `/controlepessoal/dashboard` não devolve 404.
- O login chama `/controlepessoal/api/...`.
- Os dados permanecem depois de recriar os containers.

## Segurança

- Não commitar `.env`, `.env.production` nem segredos.
- `JwtSettings__SecretKey` de produção deve ser forte e exclusivo.
- Manter as portas da aplicação restritas a `127.0.0.1`.
- A exposição pública ocorre somente pelo Nginx em 80/443.
