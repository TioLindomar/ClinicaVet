# Clínica Veterinária - Trabalho C# / .NET Core

## Identificação

- **Aluno:** Mateus Felisberto Xavier Rosa
- **Curso:** Sistemas de Informação - UNIPAM
- **Domínio escolhido:** Clínica Veterinária
  - **Tutor** (1) → **Animal** (N): um tutor (dono) pode ter vários animais, e cada animal pertence a um tutor.

### Entidades

| Tutor | Animal |
|---|---|
| Id | Id |
| Nome | Nome |
| Telefone | Especie |
| Email | DataNascimento |
| DataCadastro | Peso |
| | TutorId (FK) |

### Regras de negócio (ficam na camada Application, nos Services)

1. Não deixa excluir um tutor que ainda tem animais cadastrados.
2. A data de nascimento do animal não pode ser uma data futura.
3. O peso do animal tem que ser maior que zero (e no máximo 1000 kg).
4. O animal precisa estar ligado a um tutor que existe.
5. Telefone do tutor tem que ter DDD (10 ou 11 dígitos).

Quando uma regra é quebrada o service lança `RegraNegocioException`. No MVC a mensagem aparece no formulário e na API volta `400 Bad Request`.

## Estrutura da solução

```
ClinicaVet.sln
├── ClinicaVet.Domain          -> entidades, interfaces dos repositórios e exceções
├── ClinicaVet.Infrastructure  -> AppDbContext, mapeamentos (Fluent API), Migrations e repositórios
├── ClinicaVet.Application     -> services com as regras de negócio
└── ClinicaVet.Web             -> MVC (controllers + views Razor) e API REST (Controllers/Api)
```

O Domain não depende de nenhum outro projeto.

## Como rodar

Pré-requisitos: .NET 8 SDK e PostgreSQL rodando local (usuário `postgres` / senha `postgres`).
Se o seu Postgres tiver outra senha, é só mudar a connection string no `ClinicaVet.Web/appsettings.json`.

1. Instalar a ferramenta do EF (só precisa uma vez):

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

2. Na pasta raiz da solução, restaurar os pacotes:

```bash
dotnet restore
```

3. Rodar as migrations (cria o banco `trabalho_dotnet` e as tabelas):

```bash
dotnet ef database update --project ClinicaVet.Infrastructure --startup-project ClinicaVet.Web
```

4. Iniciar a aplicação:

```bash
dotnet run --project ClinicaVet.Web
```

Depois é só abrir o endereço que aparece no terminal (ex: `http://localhost:5168`).

- Telas MVC: `/Tutores` e `/Animais`
- Swagger: `/swagger`

## API REST

Entidade filha (Animal): `api/animais`

| Método | Rota | Retorno |
|---|---|---|
| GET | /api/animais | 200 com a lista |
| GET | /api/animais/{id} | 200 ou 404 |
| POST | /api/animais | 201 Created ou 400 |
| PUT | /api/animais/{id} | 200, 400 ou 404 |
| DELETE | /api/animais/{id} | 204 ou 404 |

Também tem a API do Tutor em `api/tutores` com os mesmos endpoints.

### Exemplo POST

Cadastrar primeiro um tutor (`POST /api/tutores`):

```json
{
  "nome": "Maria Souza",
  "telefone": "(34) 99876-5432",
  "email": "maria@email.com"
}
```

Depois o animal (`POST /api/animais`):

```json
{
  "nome": "Thor",
  "especie": "Cachorro",
  "dataNascimento": "2021-05-10",
  "peso": 12.5,
  "tutorId": 1
}
```

### Exemplo PUT

`PUT /api/animais/1`

```json
{
  "nome": "Thor",
  "especie": "Cachorro",
  "dataNascimento": "2021-05-10",
  "peso": 13.2,
  "tutorId": 1
}
```

Também deixei o arquivo `ClinicaVet.Web/ClinicaVet.Web.http` com essas requisições prontas (dá pra rodar direto no VS / VS Code com a extensão REST Client).
