using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TarefaFAcebookApi.Context;
using TarefaFAcebookApi.Models;

namespace TarefaFAcebookApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacebookController : ControllerBase
    {
        private readonly FacebookContext _context;
        public FacebookController(FacebookContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult Create(Usuario usuario)
        {
            _context.Add(usuario);
            _context.SaveChanges();
            return Ok(usuario);
        }
        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return Ok(usuario);
        }
        [HttpGet("obterPorNome/{nome}")]
        public IActionResult ObterPorNome(string nome)
        {
            var usuario = _context.Usuarios.Where(x => x.Nome.Contains(nome));
            if (usuario == null)
            {
                return NotFound();
            }
            return Ok(usuario);
        }
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Usuario usuario)
        {
            var usuarioBanco = _context.Usuarios.Find(id);
            if (usuarioBanco == null)
            {
                return NotFound("nenhum contato encontrado");
            }
            usuarioBanco.Nome = usuario.Nome;
            usuarioBanco.Email = usuario.Email;
            usuarioBanco.Senha = usuario.Senha;

            _context.Usuarios.Update(usuarioBanco);
            _context.SaveChanges();

            return Ok(usuarioBanco);
        }
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var usuarioBanco = _context.Usuarios.Find(id);
            if (usuarioBanco == null)
            {
                return NotFound("nenhum usuario encontrado");
            }
            _context.Usuarios.Remove(usuarioBanco);
            _context.SaveChanges();

            return NoContent();
        }

    }
}