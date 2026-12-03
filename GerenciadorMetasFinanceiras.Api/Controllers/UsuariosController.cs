using Microsoft.AspNetCore.Mvc;
using GerenciadorMetasFinanceiras.Core.Models.Requests;
using GerenciadorMetasFinanceiras.Core.Models.Responses;
using GerenciadorMetasFinanceiras.Core.Services;
using GerenciadorMetasFinanceiras.Core.Domain.Entities;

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
        public IActionResult ListarUsuarios(){
            List<UsuarioResponse> respostas = service.ListarUsuarios()
                .Select(ConverterParaResposta)
                .ToList();

            return Ok(new{
                message = "Usuários listados com sucesso.",
                dados = respostas
            });
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult ConsultarUsuario(long id){
            Usuario? usuario = service.ConsultarUsuario(id);

            if (usuario == null){
                return NotFound(new{
                    message = "Usuário não encontrado."
                });
            }

            return Ok(new{
                message = "Usuário consultado com sucesso.",
                dados = ConverterParaResposta(usuario)
            });
        }

        [HttpPost]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult AtualizarUsuario(
            long id, AtualizarUsuarioRequest cadastro){
            Usuario? usuario = service.AtualizarUsuario(id,cadastro.Nome,cadastro.Email
            );

            if (usuario == null){
                return NotFound(new{
                    message = "Usuário não encontrado."
                });
            }

            return Ok(new{
                message = "Usuário atualizado com sucesso.",
                dados = ConverterParaResposta(usuario)
            });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult ExcluirUsuario(long id){
            bool excluido = service.ExcluirUsuario(id);

            if (!excluido){
                return NotFound(new{
                    message = "Usuário não encontrado."
                });
            }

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