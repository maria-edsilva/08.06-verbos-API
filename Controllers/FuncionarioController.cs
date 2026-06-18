using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _09._06___Verbos_API.models;
using Microsoft.AspNetCore.Mvc;

namespace _09._06___Verbos_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FuncionarioController : ControllerBase
    {
        private static List<Funcionario> funcionarios = new();

        [HttpGet("Listar-funcionarios")]
        public IActionResult GetFuncionarios()
        {
            return Ok(funcionarios);
        }

        [HttpPost("cadastrar-funcionario")]
        public IActionResult CadrastrarFuncionario([FromBody] Funcionario funcionario)
        {
            funcionarios.Add(funcionario);
            return Ok("Funcionário Cadastrado");
        }
    }
}
    