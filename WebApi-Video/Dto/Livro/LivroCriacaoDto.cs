using WebApi_Video.Dto.Livro.Vinculo;
using WebApi_Video.Models;

namespace WebApi_Video.Dto.Livro
{
    public class LivroCriacaoDto
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public AutorVinculoDto Autor { get; set; }
    }
}
