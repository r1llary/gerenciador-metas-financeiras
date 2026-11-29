using Microsoft.AspNetCore.Mvc;
using GerenciadorMetasFinanceiras.Core.Entities;
using GerenciadorMetasFinanceiras.Core.Models.Requests;
using GerenciadorMetasFinanceiras.Core.Models.Responses;
using GerenciadorMetasFinanceiras.Core.Services;

namespace GerenciadorMetasFinanceiras.Api.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioService service;

        public UsuariosController(UsuarioService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult ListarUsuarios()
        {
            List<UsuarioResponse> respostas = service.ListarUsuarios()
                .Select(ConverterParaResposta)
                .ToList();

            return Ok(respostas);
        }

        [HttpGet("{id}")]
        public IActionResult ConsultarUsuario(long id)
        {
            Usuario? usuario = service.ConsultarUsuario(id);

            if (usuario == null)
            {
                return NotFound("Usuário não encontrado.");
            }

            return Ok(ConverterParaResposta(usuario));
        }

        [HttpPost]
        public IActionResult CadastrarUsuario(CadastroUsuarioRequest cadastro)
        {
            try
            {
                Usuario usuario = service.CadastrarUsuario(
                    cadastro.Nome,
                    cadastro.Email
                );

                return CreatedAtAction(
                    nameof(ConsultarUsuario),
                    new { id = usuario.Id },
                    ConverterParaResposta(usuario)
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarUsuario(
            long id, AtualizacaoUsuarioRequest cadastro)
        {
            try
            {
                Usuario? usuario = service.AtualizarUsuario(
                    id,
                    cadastro.Nome,
                    cadastro.Email
                );

                if (usuario == null)
                {
                    return NotFound("Usuário não encontrado.");
                }

                return Ok(ConverterParaResposta(usuario));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult ExcluirUsuario(long id)
        {
            try
            {
                bool excluido = service.ExcluirUsuario(id);

                if (!excluido)
                {
                    return NotFound("Usuário não encontrado.");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        private UsuarioResponse ConverterParaResposta(Usuario usuario)
        {
            return new UsuarioResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email
            };
        }
    }
}