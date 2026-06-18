using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _09._06___Verbos_API.models;
using Microsoft.AspNetCore.Mvc;

namespace _09._06___Verbos_API.Controllers
{
    public class LivroController
    {
        [ApiController]
        [Route("[controller]")]
        public class Livros : ControllerBase
        {
            private static List<Livro> livros = new();

            [HttpGet("lista-livros")]
            public IActionResult GetLivros()
            {
                return Ok(livros);
            }

            [HttpPost("cadastrar-livro")]
            public IActionResult CadastrarLivro(Livro livro)
            {
                livros.Add(livro);
                return Ok("Livro cadastrado com sucesso!");
            }
        }
    }
}
