# WebAPI Livros e Autores

API REST desenvolvida em **ASP.NET Core (.NET 8)** com **Entity Framework Core** e **SQL Server** para gerenciamento de autores e livros, estruturada com DTOs, injeção de dependência e respostas padronizadas (`ResponseModel<T>`).

## Tecnologias Utilizadas

- **.NET 8** (`net8.0`) / **ASP.NET Core Web API**
- **Entity Framework Core 8** (`SqlServer` + Migrations)
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore`)
- **Arquitetura em Camadas:** Controllers, Services (`IAutorInterface`, `ILivroInterface`), Models, DTOs e `AppDbContext`

## Endpoints Principais

### Autores (`/api/Autor`)
- `GET /api/Autor/ListarAutores` — Lista todos os autores cadastrados
- `GET /api/Autor/BuscarAutorPorId/{idAutor}` — Busca um autor pelo ID
- `GET /api/Autor/BuscarLivroPorIdAutor/{idAutor}` — Lista os livros vinculados a um autor
- `POST /api/Autor/CriarAutor` — Cadastra um novo autor (`AutorCriacaoDto`)
- `PUT /api/Autor/EditarAutor` — Atualiza os dados de um autor (`AutorEdicaoDto`)
- `DELETE /api/Autor/ExcluirAutor?idAutor={id}` — Remove um autor

### Livros (`/api/Livro`)
- `GET /api/Livro/ListarLivros` — Lista todos os livros cadastrados
- `GET /api/Livro/BuscarLivroPorId/{idLivro}` — Busca um livro pelo ID
- `GET /api/Livro/BuscarAutorPorIdLivro/{idAutor}` — Busca informações relacionadas ao autor/livro
- `POST /api/Livro/CriarLivro` — Cadastra um novo livro (`LivroCriacaoDto`)
- `PUT /api/Livro/EditarLivro` — Atualiza um livro (`LivroEdicaoDto`)
- `DELETE /api/Livro/ExcluirLivro?idLivro={id}` — Remove um livro

## Como Executar Localmente

1. Clone o repositório:
```bash
git clone https://github.com/mrhugohenrique/webapi-livros-autores.git
cd webapi-livros-autores
```

2. Configure a string de conexão `DefaultConnection` em `WebApi-Video/appsettings.json`.

3. Aplique as migrations e inicie a API:
```bash
dotnet restore
dotnet ef database update --project WebApi-Video
dotnet run --project WebApi-Video
```

4. Em ambiente de desenvolvimento, acesse a documentação interativa do Swagger em `/swagger`.

## Licença

Este projeto está sob a licença MIT — veja o arquivo [LICENSE.txt](LICENSE.txt) para mais detalhes.

## Autor

**Hugo Henrique**
- GitHub: [@mrhugohenrique](https://github.com/mrhugohenrique)
- LinkedIn: [linkedin.com/in/mrhugohenrique](https://www.linkedin.com/in/mrhugohenrique/)
