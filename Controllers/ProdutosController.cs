using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _09._06___Verbos_API.models;
using API_CRUD;
using Microsoft.AspNetCore.Mvc;

namespace API_CRUD.Controllers 
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutoController : ControllerBase
    {
        static List<Produto> produtos = new List<Produto>
        {
            new Produto {Id = 1, Nome = "Mouse", Preco = 299.99},
            new Produto {Id = 2, Nome = "Teclado", Preco = 250.99},
            new Produto {Id = 3, Nome = "PS5", Preco = 3899.80},
            new Produto {Id = 4, Nome = "Makita", Preco = 380.50},
            new Produto {Id = 5, Nome = "Gta 6", Preco = 500.99}
        };

        [HttpGet("lista-produtos")]
        public IActionResult Get()
        {
            return Ok(produtos);
        }

        [HttpGet("produtos-acima-de-100")]
        public IActionResult ProdutosAcimaDe100()
        {
            var produtosFiltrados = produtos
                .Where(p => p.Preco > 100)
                .ToList();
            
            if (!produtosFiltrados.Any())
            {
                return NotFound("Nenhum produto acima de 100 foi encontrado");
            }
            return Ok(produtosFiltrados);
        }

    }

    internal class Produto
    {
        public double Preco { get; internal set; }
        public string Nome { get; internal set; }
        public int Id { get; internal set; }
    }
}