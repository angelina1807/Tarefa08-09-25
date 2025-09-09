using System;
using Microsoft.AspNetCore.Mvc;

namespace Tarefa08._09._25.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet("Hello")]
        public IActionResult Get()
        {
            string mensagem = "Olá, Mundo!";
            return Ok(new { mensagem });
        }

        [HttpGet("Apresentar/{nome}")]
        public IActionResult Apresentar(string nome)
        {
            string mensagem = $"Olá, meu nome é {nome}";
            return Ok(new { mensagem });
        }

        [HttpGet("DataHora")]
        public IActionResult DataHora()
        {
            string data = DateTime.Now.ToLongDateString();
            string hora = DateTime.Now.ToShortTimeString();
            return Ok(new
            {
                data,
                hora
            });
        }
    }
}
