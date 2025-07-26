using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_Video.Dto.Autor;
using WebApi_Video.Models;
using WebApi_Video.Services.Autor;

namespace WebApi_Video.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutorController : ControllerBase
    {
        private readonly IAutorInterface _autorInterface;
        public AutorController(IAutorInterface autorInterface)
        {
            _autorInterface = autorInterface;
        }

        [HttpGet("ListarAutores")]
        public async Task<ActionResult<ResponseModel<List<AutorModel>>>> ListarAutores()
        {
            var autores = await _autorInterface.ListarAutores();
            if (!autores.Status)
            {
                return BadRequest(autores);
            }
            return Ok(autores);
        }

        [HttpGet("BuscarAutorPorId/{idAutor}")]
        public async Task<ActionResult<ResponseModel<AutorModel>>> BuscarAutorPorId(int idAutor)
        {
            var autor = await _autorInterface.BuscarAutorPorId(idAutor);
            if (!autor.Status)
            {
                return BadRequest(autor);
            }
            return Ok(autor);
        }

        [HttpGet("BuscarLivroPorIdAutor/{idAutor}")]
        public async Task<ActionResult<ResponseModel<AutorModel>>> BuscarLivroPorIdAutor(int idAutor)
        {
            var autor = await _autorInterface.BuscarLivroPorIdAutor(idAutor);
            if (!autor.Status)
            {
                return BadRequest(autor);
            }
            return Ok(autor);

        }
        [HttpPost("CriarAutor")]
        public async Task<ActionResult<ResponseModel<List<AutorModel>>>> CriarAutor(AutorCriacaoDto autorCriacaoDto)
        {
            if (autorCriacaoDto == null)
            {
                return BadRequest(new ResponseModel<List<AutorModel>> { Mensagem = "Dados inválidos", Status = false });
            }
            var resultado = await _autorInterface.CriarAutor(autorCriacaoDto);
            if (!resultado.Status)
            {
                return BadRequest(resultado);
            }
            return Ok(resultado);
        }

        [HttpPut("EditarAutor")]
        public async Task<ActionResult<ResponseModel<List<AutorModel>>>> EditarAutor(AutorEdicaoDto autorEdicaoDto)
        {
            if (autorEdicaoDto == null)
            {
                return BadRequest(new ResponseModel<List<AutorModel>> { Mensagem = "Dados inválidos", Status = false });
            }
            var resultado = await _autorInterface.EditarAutor(autorEdicaoDto);
            if (!resultado.Status)
            {
                return BadRequest(resultado);
            }
            return Ok(resultado);
        }

        [HttpDelete("ExcluirAutor")]
        public async Task<ActionResult<ResponseModel<List<AutorModel>>>> ExcluirAutor(int idAutor)
        {
            var resultado = await _autorInterface.ExcluirAutor(idAutor);
            if (!resultado.Status)
            {
                return BadRequest(resultado);
            }
            return Ok(resultado);
        }

    }
}

