using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_Video.Dto.Livro;
using WebApi_Video.Models;
using WebApi_Video.Services.Autor;
using WebApi_Video.Services.Livro;

namespace WebApi_Video.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivroController : ControllerBase
    {
        private readonly ILivroInterface _livroInterface;
        public LivroController(ILivroInterface livroInterface)
        {
            _livroInterface = livroInterface;
        }
        [HttpGet("ListarLivros")]
        public async Task<ActionResult<ResponseModel<List<LivroModel>>>> ListarLivros()
        {
            var livros = await _livroInterface.ListarLivros();
            if (!livros.Status)
            {
                return BadRequest(livros);
            }
            return Ok(livros);
        }
        [HttpGet("BuscarLivroPorId/{idLivro}")]
        public async Task<ActionResult<ResponseModel<LivroModel>>> BuscarLivroPorId(int idLivro)
        {
            var livro = await _livroInterface.BuscarLivroPorId(idLivro);
            if (!livro.Status)
            {
                return BadRequest(livro);
            }
            return Ok(livro);
        }

        [HttpGet("BuscarAutorPorIdLivro/{idAutor}")]
        public async Task<ActionResult<ResponseModel<AutorModel>>> BuscaLivroPorIdAutor(int idAutor)
        {
            var livro = await _livroInterface.BuscaLivroPorIdAutor(idAutor);
            if (!livro.Status)
            {
                return BadRequest(livro);
            }
            return Ok(livro);

        }
        [HttpPost("CriarLivro")]
        public async Task<ActionResult<ResponseModel<List<LivroModel>>>> CriarLivro(LivroCriacaoDto livroCriacaoDto)
        {
            if (livroCriacaoDto == null)
            {
                return BadRequest(new ResponseModel<List<LivroModel>> { Mensagem = "Dados inválidos", Status = false });
            }
            var resultado = await _livroInterface.CriarLivro(livroCriacaoDto);
            if (!resultado.Status)
            {
                return BadRequest(resultado);
            }
            return Ok(resultado);
        }

        [HttpPut("EditarLivro")]
        public async Task<ActionResult<ResponseModel<List<LivroModel>>>> EditarLivro(LivroEdicaoDto livroEdicaoDto)
        {
            if (livroEdicaoDto == null)
            {
                return BadRequest(new ResponseModel<List<LivroModel>> { Mensagem = "Dados inválidos", Status = false });
            }
            var resultado = await _livroInterface.EditarLivro(livroEdicaoDto);
            if (!resultado.Status)
            {
                return BadRequest(resultado);
            }
            return Ok(resultado);
        }

        [HttpDelete("ExcluirLivro")]
        public async Task<ActionResult<ResponseModel<List<LivroModel>>>> ExcluirLivro(int idLivro)
        {
            var resultado = await _livroInterface.ExcluirLivro(idLivro);
            if (!resultado.Status)
            {
                return BadRequest(resultado);
            }
            return Ok(resultado);
        }
    }
}
