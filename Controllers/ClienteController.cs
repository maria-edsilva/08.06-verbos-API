using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _09._06___Verbos_API.models;
using Microsoft.AspNetCore.Mvc;

namespace _09._06___Verbos_API.Controllers
{
    namespace API_CRUD.Controllers
    {
        [ApiController]
        [Route("[controller]")]
        public class ClienteController : ControllerBase
        {
            private static List<Cliente> clientes = new List<Cliente>
        {
            new Cliente {Id = 1, Nome = "Naty"},
            new Cliente {Id = 2, Nome = "Duda"},
            new Cliente {Id = 3, Nome = "Bryan"},
            new Cliente {Id = 4, Nome = "Wendel"},
            new Cliente {Id = 5, Nome = "Lucas"},
            new Cliente {Id = 6, Nome = "Eduardo"},
            new Cliente {Id = 7, Nome = "Isadora"},
            new Cliente {Id = 8, Nome = "Isabele"},
            new Cliente {Id = 9, Nome = "Samuel"},
            new Cliente {Id = 10, Nome = "Penelope"}
        };

            [HttpGet("lista-clientes")]
            public IActionResult Get()
            {
                return Ok(clientes);
            }

            [HttpPost]
            public IActionResult CadastrarCliente(Cliente cliente)
            {
                clientes.Add(cliente);
                return Ok(cliente);
            }
        }
    }
}
