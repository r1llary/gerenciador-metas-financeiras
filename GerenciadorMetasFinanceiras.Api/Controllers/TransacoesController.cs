
using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Enums;
using GerenciadorMetasFinanceiras.Core.Models;
using GerenciadorMetasFinanceiras.Core.Models.Requests;
using GerenciadorMetasFinanceiras.Core.Models.Responses;
using GerenciadorMetasFinanceiras.Core.Services;
using Microsoft.AspNetCore.Mvc;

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
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult ListarTransacoes(long metaFinanceiraId, [FromQuery] int? pagina, [FromQuery] string? ordenarPor, [FromQuery] string? direcao, [FromQuery] TipoTransacao? tipo, [FromQuery] DateTime? dataInicio, [FromQuery] DateTime? dataFim)
        {
            if (pagina == null)
            {
                List<TransacaoResponse> respostas = service.ListarExtratoFiltrado(metaFinanceiraId, tipo, dataInicio, dataFim)
                    .Select(ConverterItemExtrato)
                    .ToList();

                return Ok(new
                {
                    message = "Transações listadas com sucesso.",
                    dados = respostas
                });
            }

            ResultadoPaginado<ItemExtrato> resultado = service.ListarExtratoPaginado(metaFinanceiraId, ordenarPor, direcao, pagina.Value, tipo, dataInicio, dataFim);

            return Ok(new
            {
                message = "Transações listadas com sucesso.",
                dados = resultado.Itens.Select(ConverterItemExtrato).ToList(),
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
        [ProducesResponseType(typeof(List<TransacaoResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(TransacaoResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult ExportarTransacoes(long metaFinanceiraId, [FromQuery] string? ordenarPor, [FromQuery] string? direcao, [FromQuery] TipoTransacao? tipo, [FromQuery] DateTime? dataInicio, [FromQuery] DateTime? dataFim)
        {
            byte[] arquivo = service.ExportarExtratoCsv(metaFinanceiraId, ordenarPor, direcao, tipo, dataInicio, dataFim);
            return File(arquivo, "text/csv; charset=utf-8", "transacoes.csv");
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

        private TransacaoResponse ConverterItemExtrato(ItemExtrato item)
        {

            TransacaoResponse resposta = ConverterParaResposta(item.Transacao);
            resposta.SaldoApos = item.SaldoApos;
            return resposta;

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
