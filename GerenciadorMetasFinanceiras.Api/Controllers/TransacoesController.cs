using Microsoft.AspNetCore.Mvc;
using GerenciadorMetasFinanceiras.Core.Entities;
using GerenciadorMetasFinanceiras.Core.Models.Requests;
using GerenciadorMetasFinanceiras.Core.Models.Responses;
using GerenciadorMetasFinanceiras.Core.Services;

namespace GerenciadorMetasFinanceiras.Api.Controllers
{
    [ApiController]
    [Route("api/metas/{metaFinanceiraId:long}/transacoes")]
    public class TransacoesController : ControllerBase
    {
        private readonly TransacaoService service;

        public TransacoesController(TransacaoService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult ListarTransacoes(long metaFinanceiraId)
        {
            try
            {
                List<TransacaoResponse> respostas =
                    service.ListarTransacoesPorMeta(metaFinanceiraId)
                        .Select(ConverterParaResposta)
                        .ToList();

                return Ok(respostas);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult RegistrarTransacao(
            long metaFinanceiraId,
            CadastroTransacaoRequest cadastro)
        {
            try
            {
                Transacao transacao = service.RegistrarTransacao(
                    metaFinanceiraId,
                    cadastro.Tipo,
                    cadastro.Valor
                );

                return StatusCode(
                    StatusCodes.Status201Created,
                    ConverterParaResposta(transacao)
                );
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        private TransacaoResponse ConverterParaResposta(Transacao transacao)
        {
            return new TransacaoResponse
            {
                Id = transacao.Id,
                MetaFinanceiraId = transacao.MetaFinanceiraId,
                Tipo = transacao.Tipo,
                Valor = transacao.Valor,
                Data = transacao.Data
            };
        }
    }
}