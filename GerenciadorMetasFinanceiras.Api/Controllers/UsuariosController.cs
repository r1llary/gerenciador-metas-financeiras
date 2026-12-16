using Microsoft.AspNetCore.Mvc;
using GerenciadorMetasFinanceiras.Core.Models.Requests;
using GerenciadorMetasFinanceiras.Core.Models.Responses;
using GerenciadorMetasFinanceiras.Core.Services;
using GerenciadorMetasFinanceiras.Core.Models;
using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using System.Runtime.InteropServices;

namespace GerenciadorMetasFinanceiras.Api.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase{
        private readonly UsuarioService service;

        public UsuariosController(UsuarioService service){
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<UsuarioResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult ListarUsuarios([FromQuery] string? busca, [FromQuery] int? pagina, [FromQuery] string? ordenarPor, [FromQuery] string? direcao)
        {
            if (pagina == null)
            {
                List<UsuarioResponse> respostas = service.ListarUsuarios(busca)
                    .Select(ConverterParaResposta)
                    .ToList();

                return Ok(new
                {
                    message = "Usuários listados com sucesso.",
                    dados = respostas
                });
            }

            ResultadoPaginado<Usuario> resultado = service.ListarUsuariosPaginado(busca, ordenarPor, direcao, pagina.Value);

            return Ok(new
            {
                message = "Usuários listados com sucesso.",
                dados = resultado.Itens.Select(ConverterParaResposta).ToList(),
                paginacao = new
                {
                    pagina = resultado.Pagina,
                    tamanhoPagina = resultado.TamanhoPagina,
                    totalRegistros = resultado.TotalRegistros,
                    totalPaginas = resultado.TotalPaginas
                }
            });
        }

        [HttpGet("exportar")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult ExportarUsuarios([FromQuery] string? busca, [FromQuery] string? ordenarPor, [FromQuery] string? direcao)
        {
            byte[] arquivo = service.ExportarUsuariosCsv(busca, ordenarPor, direcao);
            return File(arquivo, "text/csv; charset=utf-8", "usuarios.csv"); 
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status500InternalServerError)]

        public IActionResult ConsultarUsuario(long id){
            Usuario usuario = service.ConsultarUsuario(id);

            return Ok(new{
                message = "Usuário consultado com sucesso.",
                dados = ConverterParaResposta(usuario)
            });
        }

        [HttpPost]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult CadastrarUsuario(CadastrarUsuarioRequest cadastro){
            Usuario usuario = service.CadastrarUsuario(cadastro.Nome,cadastro.Email
            );

            return CreatedAtAction(nameof(ConsultarUsuario),new { id = usuario.Id },new{
                    message = "Usuário cadastrado com sucesso.",
                    dados = ConverterParaResposta(usuario)
                }
            );
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status409Conflict)]
        public IActionResult AtualizarUsuario(
            long id, AtualizarUsuarioRequest cadastro){
            Usuario usuario = service.AtualizarUsuario(id,cadastro.Nome,cadastro.Email
            );

            return Ok(new{
                message = "Usuário atualizado com sucesso.",
                dados = ConverterParaResposta(usuario)
            });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status409Conflict)]
        public IActionResult ExcluirUsuario(long id){
            bool excluido = service.ExcluirUsuario(id);

            return Ok(new{
                message = "Usuário excluído com sucesso."
            });
        }

        private UsuarioResponse ConverterParaResposta(Usuario usuario){
            return new UsuarioResponse{
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Ativo = usuario.Ativo,
                DataCriacao = usuario.DataCriacao,
                DataAlteracao = usuario.DataAlteracao
            };
        }
    }
}