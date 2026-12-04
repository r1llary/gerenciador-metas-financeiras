
using Microsoft.AspNetCore.Mvc;
using GerenciadorMetasFinanceiras.Core.Models.Requests;
using GerenciadorMetasFinanceiras.Core.Services;
using GerenciadorMetasFinanceiras.Core.Models.Responses;
using GerenciadorMetasFinanceiras.Core.Domain.Entities;

namespace GerenciadorMetasFinanceiras.Api.Controllers
{
    [ApiController]
    [Route("api/metas")]
    public class MetasFinanceirasController : ControllerBase{
        private readonly MetaFinanceiraService service;

        public MetasFinanceirasController(MetaFinanceiraService service){
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<MetaFinanceiraResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult ListarMetas(){
            List<MetaFinanceiraResponse> respostas = service.ListarMetas()
                .Select(ConverterParaResposta)
                .ToList();

            return Ok(new{
                message = "Metas financeiras listadas com sucesso.",
                dados = respostas
            });
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status404NotFound)]
        public IActionResult ConsultarMeta(long id){
            MetaFinanceira? meta = service.ConsultarMeta(id);

            if (meta == null){
                return NotFound(new{
                    message = "Meta financeira não encontrada."
                });
            }

            return Ok(new{
                message = "Meta financeira consultada com sucesso.",
                dados = ConverterParaResposta(meta)
            });
        }

        [HttpPost]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status400BadRequest)]
        public IActionResult CadastrarMeta(CadastrarMetaFinanceiraRequest cadastro){
            MetaFinanceira meta = service.CadastrarMeta(
                cadastro.Nome,
                cadastro.ValorObjetivo,
                cadastro.UsuarioId
            );

            return CreatedAtAction(nameof(ConsultarMeta), new { id = meta.Id },
                new{
                    message = "Meta financeira cadastrada com sucesso.",
                    dados = ConverterParaResposta(meta)
                }
            );
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult AtualizarMeta(
            long id, AtualizarMetaFinanceiraRequest cadastro){
            MetaFinanceira? meta = service.AtualizarMeta(id,cadastro.Nome,cadastro.ValorObjetivo);

            if (meta == null){
                return NotFound(new{
                    message = "Meta financeira não encontrada."
                });
            }

            return Ok(new{
                message = "Meta financeira atualizada com sucesso.",
                dados = ConverterParaResposta(meta)
            });
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult AtualizarMetaParcial(
            long id, AtualizarMetaFinanceiraParcialRequest cadastro){
            MetaFinanceira? meta = service.AtualizarMetaParcial(
                id,
                cadastro.Nome,
                cadastro.ValorObjetivo
            );

            if (meta == null){
                return NotFound(new
                {
                    message = "Meta financeira não encontrada."
                });
            }

            return Ok(new{
                message = "Meta financeira atualizada com sucesso.",
                dados = ConverterParaResposta(meta)
            });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult ExcluirMeta(long id){
            bool excluida = service.ExcluirMeta(id);

            if (!excluida){
                return NotFound(new{
                    message = "Meta financeira não encontrada."
                });
            }

            return Ok(new{
                message = "Meta financeira excluída com sucesso."
            });
        }

        private MetaFinanceiraResponse ConverterParaResposta(MetaFinanceira meta){
            return new MetaFinanceiraResponse{
                Id = meta.Id,
                Nome = meta.Nome,
                ValorObjetivo = meta.ValorObjetivo,
                ValorEconomizado = service.CalcularValorEconomizado(meta.Id)
            };
        }
    }
}
