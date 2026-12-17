
using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using GerenciadorMetasFinanceiras.Core.Models;
using GerenciadorMetasFinanceiras.Core.Models.Requests;
using GerenciadorMetasFinanceiras.Core.Models.Responses;
using GerenciadorMetasFinanceiras.Core.Services;
using Microsoft.AspNetCore.Mvc;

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
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult ListarMetas([FromQuery] long? usuarioId, [FromQuery] int? pagina, [FromQuery] string? ordenarPor, [FromQuery] string? direcao)
        {
            if (pagina == null)
            {
                List<MetaFinanceiraResponse> respostas = service.ListarMetas(usuarioId)
                    .Select(ConverterParaResposta)
                    .ToList();

                return Ok(new
                {
                    message = "Metas financeiras listadas com sucesso.",
                    dados = respostas
                });
            }

            ResultadoPaginado<MetaFinanceira> resultado = service.ListarMetasPaginado(usuarioId, ordenarPor, direcao, pagina.Value);

            return Ok(new
            {
                message = "Metas financeiras listadas com sucesso.",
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
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status404NotFound)]
        public IActionResult ExportarMetas([FromQuery] long? usuarioId, [FromQuery] string? ordenarPor, [FromQuery] string? direcao)
        {
            byte[] arquivo = service.ExportarMetasCsv(usuarioId, ordenarPor, direcao);
            return File(arquivo, "text/csv; charset=utf-8", "metas.csv");
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(MetaFinanceiraResponse), StatusCodes.Status404NotFound)]
        public IActionResult ConsultarMeta(long id){
            MetaFinanceira meta = service.ConsultarMeta(id);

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
            MetaFinanceira meta = service.AtualizarMeta(id,cadastro.Nome,cadastro.ValorObjetivo);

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
            MetaFinanceira meta = service.AtualizarMetaParcial(id,cadastro.Nome,cadastro.ValorObjetivo);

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

            return Ok(new{
                message = "Meta financeira excluída com sucesso."
            });
        }

        private MetaFinanceiraResponse ConverterParaResposta(MetaFinanceira meta){
            decimal valorEconomizado = service.CalcularValorEconomizado(meta.Id);

            return new MetaFinanceiraResponse
            {
                Id = meta.Id,
                UsuarioId = meta.UsuarioId,
                NomeUsuario = service.ObterNomeDoUsuario(meta.UsuarioId),
                Nome = meta.Nome,
                ValorObjetivo = meta.ValorObjetivo,
                ValorEconomizado = valorEconomizado,
                Concluida = service.MetaEstaConcluida(meta.ValorObjetivo, valorEconomizado),
                PercentualProgresso = service.CalcularPercentualProgresso(meta.ValorObjetivo, valorEconomizado)
            };
        }
    }
}
