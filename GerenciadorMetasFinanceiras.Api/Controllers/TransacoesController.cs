
using Microsoft.AspNetCore.Mvc;
using GerenciadorMetasFinanceiras.Core.Models.Requests;
using GerenciadorMetasFinanceiras.Core.Models.Responses;
using GerenciadorMetasFinanceiras.Core.Services;
using GerenciadorMetasFinanceiras.Core.Domain.Entities;

namespace GerenciadorMetasFinanceiras.Api.Controllers
{
    [ApiController]
    [Route("api/metas/{metaFinanceiraId:long}/transacoes")]
    public class TransacoesController : ControllerBase{
        private readonly TransacaoService service;

        public TransacoesController(TransacaoService service){
            this.service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<TransacaoResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult ListarTransacoes(long metaFinanceiraId){
            List<TransacaoResponse> respostas =
    service.ListarExtratoPorMeta(metaFinanceiraId)
        .Select(item => {
            TransacaoResponse resposta = ConverterParaResposta(item.Transacao);
            resposta.SaldoApos = item.SaldoApos;
            return resposta;
        })
        .ToList();

            return Ok(new{
                message = "Transações listadas com sucesso.",
                dados = respostas
            });
        }

        [HttpPost]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status409Conflict)]
        public IActionResult RegistrarTransacao(long metaFinanceiraId,RegistrarTransacaoRequest cadastro){
            Transacao transacao = service.RegistrarTransacao(metaFinanceiraId,cadastro.Tipo,cadastro.Valor);

            return StatusCode(
                StatusCodes.Status201Created,
                new{
                    message = "Transação registrada com sucesso.",
                    dados = ConverterParaResposta(transacao)
                }
            );
        }

        private TransacaoResponse ConverterParaResposta(Transacao transacao){
            return new TransacaoResponse{
                Id = transacao.Id,
                MetaFinanceiraId = transacao.MetaFinanceiraId,
                Tipo = transacao.Tipo,
                Valor = transacao.Valor,
                Data = transacao.Data
            };
        }
    }
}
