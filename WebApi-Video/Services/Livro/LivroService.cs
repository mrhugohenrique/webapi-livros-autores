using Microsoft.EntityFrameworkCore;
using WebApi_Video.Data;
using WebApi_Video.Dto.Livro;
using WebApi_Video.Models;

namespace WebApi_Video.Services.Livro
{
    public class LivroService : ILivroInterface
    {
        private readonly AppDbContext _context;
        public LivroService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ResponseModel<LivroModel>> BuscarLivroPorId(int idLivro)
        {
            ResponseModel<LivroModel> resposta = new ResponseModel<LivroModel>();
            try
            {
                var livro = await _context.Livros
                    .Include(a => a.Autor)
                    .FirstOrDefaultAsync(livroBanco => livroBanco.Id == idLivro);
                if (livro == null)
                {
                    resposta.Mensagem = "Nenhum registro localizado";
                    resposta.Status = true;
                    return resposta;
                }

                resposta.Dados = livro;
                resposta.Mensagem = "Livro Localizado";
                return resposta;


            }
            catch (Exception ex)
            {
                resposta.Mensagem = $"Erro buscar autor: {ex.Message}";
                resposta.Status = false;
                return resposta;

            }
        }

        public async Task<ResponseModel<List<LivroModel>>> BuscaLivroPorIdAutor(int idAutor)
        {
            ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();
            try
            {
                var livro = await _context.Livros
                    .Include(a => a.Autor)
                    .Where(livroBanco => livroBanco.Autor.Id == idAutor).ToListAsync();

                if (livro == null)
                {
                    resposta.Mensagem = "Nenhum livro encontrado para o autor especificado.";
                    resposta.Status = false;
                    return resposta;
                }


                resposta.Dados = livro;
                resposta.Mensagem = "livros localizados com sucesso.";
                resposta.Status = true;
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = $"Erro: {ex.Message}";
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<LivroModel>>> CriarLivro(LivroCriacaoDto livroCriacaoDto)
        {
            ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();
            try
            {
                var autor = await _context.Autores.FirstOrDefaultAsync(a => a.Id == livroCriacaoDto.Autor.Id);

                if (autor == null)
                {
                    resposta.Mensagem = "Autor não encontrado.";
                    resposta.Status = false;
                    return resposta;
                }



                var livro = new LivroModel
                {
                    Titulo = livroCriacaoDto.Titulo,
                    Descricao = livroCriacaoDto.Descricao,
                    Autor = autor
                };
                _context.Livros.Add(livro);
                await _context.SaveChangesAsync();
                resposta.Dados = new List<LivroModel> { livro };
                resposta.Mensagem = "Livro criado com sucesso.";
                resposta.Status = true;
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = $"Erro ao criar livro: {ex.Message}";
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<LivroModel>>> EditarLivro(LivroEdicaoDto livroEdicaoDto)
        {
            ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();
            try
            {
                var livro = await _context.Livros
                    .Include(a => a.Autor)
                    .FirstOrDefaultAsync(livroBanco => livroBanco.Id == livroEdicaoDto.Id);

                var autor = await _context.Autores.FirstOrDefaultAsync(a => a.Id == livroEdicaoDto.Autor.Id);

                if (livro == null)
                {
                    resposta.Mensagem = "Nenhum livro encontrado para edição.";
                    resposta.Status = false;
                    return resposta;
                }
                if (autor == null)
                {
                    resposta.Mensagem = "Autor não encontrado.";
                    resposta.Status = false;
                    return resposta;
                }
                livro.Titulo = livroEdicaoDto.Titulo;
                livro.Descricao = livroEdicaoDto.Descricao;
                livro.Autor = autor;
                _context.Livros.Update(livro);
                await _context.SaveChangesAsync();
                resposta.Dados = new List<LivroModel> { livro };
                resposta.Mensagem = "Livro editado com sucesso.";
                resposta.Status = true;
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = $"Erro ao editar livro: {ex.Message}";
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<LivroModel>>> ExcluirLivro(int idLivro)
        {
            ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();
            try
            {
                var livro = await _context.Livros.FirstOrDefaultAsync(livroBanco => livroBanco.Id == idLivro);
                if (livro == null)
                {
                    resposta.Mensagem = "Nenhum livro encontrado para exclusão.";
                    resposta.Status = false;
                    return resposta;
                }
                _context.Remove(livro);
                await _context.SaveChangesAsync();
                resposta.Mensagem = "Livro excluído com sucesso.";
                resposta.Status = true;
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = $"Erro ao excluir livro: {ex.Message}";
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<LivroModel>>> ListarLivros()
        {
            ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();
            try
            {
                var livros = await _context.Livros.Include(a => a.Autor).ToListAsync();
                if (livros == null || !livros.Any())
                {
                    resposta.Mensagem = "Nenhum livro encontrado.";
                    resposta.Status = true;
                    return resposta;
                }
                resposta.Dados = livros;
                resposta.Mensagem = "Livros localizados com sucesso.";
                resposta.Status = true;
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = $"Erro ao listar livros: {ex.Message}";
                resposta.Status = false;
                return resposta;
            }
        }
    }
}
