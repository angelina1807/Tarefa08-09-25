using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Tarefa08_09_25.Models;

namespace Tarefa08_09_25.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController : ControllerBase
    {
        // Lista em memória
        private static List<Usuario> usuarios = new List<Usuario>();
        private static int proximoId = 1;

        // 4 - Calcular idade
        [HttpGet("idade/{nome}/{dataNascimento}")]
        public IActionResult CalcularIdade(string nome, DateTime dataNascimento)
        {
            int idade = DateTime.Now.Year - dataNascimento.Year;
            if (dataNascimento > DateTime.Now.AddYears(-idade))
            {
                idade--;
            }

            return Ok(new
            {
                Nome = nome,
                Idade = idade
            });
        }

        // 5 - Cadastrar usuário (POST)
        [HttpPost("cadastrar")]
        public IActionResult Cadastrar([FromBody] Usuario usuario)
        {
            usuario.Id = proximoId++;
            usuarios.Add(usuario);

            return Ok(new
            {
                mensagem = $"usuario {usuario.Nome} cadastrada com sucesso!"
            });
        }

        // 6 - Listar todos usuários
        [HttpGet("listar")]
        public IActionResult Listar()
        {
            return Ok(usuarios);
        }

        // 7 - Buscar usuário por ID
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound(new { erro = "Usuario não encontrado" });
            }

            return Ok(usuario);
        }

        // 8 - Atualizar usuário
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] Usuario usuarioAtualizado)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound(new { erro = "Usuario não encontrado" });
            }

            usuario.Nome = usuarioAtualizado.Nome;
            usuario.Idade = usuarioAtualizado.Idade;

            return Ok(new { mensagem = $"Usuário {usuario.Nome} atualizado com sucesso!" });
        }

        // 9 - Deletar usuário
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound(new { erro = "Usuario não encontrado" });
            }

            usuarios.Remove(usuario);

            return Ok(new { mensagem = $"Usuário {usuario.Nome} removido com sucesso!" });
        }
    }
}
