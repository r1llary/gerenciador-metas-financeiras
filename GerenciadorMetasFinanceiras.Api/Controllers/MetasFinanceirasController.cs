
using Microsoft.AspNetCore.Mvc;
using GerenciadorMetasFinanceiras.Core.Models.Requests;
using GerenciadorMetasFinanceiras.Core.Services;
using GerenciadorMetasFinanceiras.Core.Entities;
using GerenciadorMetasFinanceiras.Core.Models.Responses;

namespace GerenciadorMetasFinanceiras.Api.Controllers
{
    [ApiController]
    [Route("api/metas")]
    public class MetasFinanceirasController : ControllerBase
    {
        private readonly MetaFinanceiraService service;

        public MetasFinanceirasController(MetaFinanceiraService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult ListarMetas()
        {
            List<MetaFinanceiraResponse> respostas = service.ListarMetas()
                .Select(ConverterParaResposta)
                .ToList();

            return Ok(respostas);
        }

        [HttpGet("{id}")]
        public IActionResult ConsultarMeta(long id)
        {
            MetaFinanceira? meta = service.ConsultarMeta(id);

            if (meta == null)
            {
                return NotFound("Meta financeira não encontrada.");
            }

            return Ok(ConverterParaResposta(meta));
        }

        [HttpPost]
        public IActionResult CadastrarMeta(CadastroMetaFinanceiraRequest cadastro)
        {
            try
            {
                MetaFinanceira meta = service.CadastrarMeta(
                    cadastro.Nome,
                    cadastro.ValorObjetivo,
                    cadastro.UsuarioId
                );

                return CreatedAtAction(
                    nameof(ConsultarMeta),
                    new { id = meta.Id },
                    ConverterParaResposta(meta)
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarMeta(
            long id, AtualizacaoMetaFinanceiraRequest cadastro)
        {
            try
            {
                MetaFinanceira? meta = service.AtualizarMeta(
                    id,
                    cadastro.Nome,
                    cadastro.ValorObjetivo
                );

                if (meta == null)
                {
                    return NotFound("Meta financeira não encontrada.");
                }

                return Ok(ConverterParaResposta(meta));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}")]
        public IActionResult AtualizarMetaParcial(
            long id, AtualizacaoParcialMetaFinanceiraRequest cadastro)
        {
            try
            {
                MetaFinanceira? meta = service.AtualizarMetaParcial(
                    id,
                    cadastro.Nome,
                    cadastro.ValorObjetivo
                );

                if (meta == null)
                {
                    return NotFound("Meta financeira não encontrada.");
                }

                return Ok(ConverterParaResposta(meta));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult ExcluirMeta(long id)
        {
            try
            {
                bool excluida = service.ExcluirMeta(id);

                if (!excluida)
                {
                    return NotFound("Meta financeira não encontrada.");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        private MetaFinanceiraResponse ConverterParaResposta(MetaFinanceira meta)
        {
            return new MetaFinanceiraResponse
            {
                Id = meta.Id,
                Nome = meta.Nome,
                ValorObjetivo = meta.ValorObjetivo,
                ValorEconomizado = service.CalcularValorEconomizado(meta.Id)
            };
        }
    }
}
