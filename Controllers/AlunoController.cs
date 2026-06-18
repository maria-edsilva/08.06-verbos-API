using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _09._06___Verbos_API.models;
using Microsoft.AspNetCore.Mvc;

namespace _09._06___Verbos_API.Controllers
{
    [ApiController]
    [Route ("[controller]")]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>
        {
            new Aluno {Id = 1, Nome = "Naty", Nota = 8.5},
            new Aluno {Id = 2, Nome = "Duda", Nota = 9.0},
            new Aluno {Id = 3, Nome = "Bryan", Nota = 7.5},
            new Aluno {Id = 4, Nome = "Wendel", Nota = 9.5},
            new Aluno {Id = 5, Nome = "Matheus", Nota = 6.0},
            new Aluno {Id = 6, Nome = "Eduardo", Nota = 8.0},
            new Aluno {Id = 7, Nome = "Isadora", Nota = 7.0},
            new Aluno {Id = 8, Nome = "Isabely", Nota = 10},
            new Aluno {Id = 9, Nome = "Penélope", Nota = 8.5},
            new Aluno {Id = 10, Nome = "Samuel", Nota = 1.5}
        };

        [HttpGet("lista-alunos")]

        public IActionResult Get()
        {
            return Ok(alunos);
        }

        [HttpGet("{id}")]
        public IActionResult BuscarAluno(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);
            if (aluno == null)
            {
                return NotFound("Aluno não encontrado");
            }
            return Ok(aluno);
        }

        [HttpPost]
        public IActionResult CadastrarAluno(Aluno aluno)
        {
            alunos.Add(aluno);
            return Ok(aluno);
        }
    }
}
