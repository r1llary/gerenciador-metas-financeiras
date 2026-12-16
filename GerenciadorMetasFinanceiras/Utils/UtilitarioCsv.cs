using GerenciadorMetasFinanceiras.Core.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Text;

namespace GerenciadorMetasFinanceiras.Core.Utils
{
    public static class UtilitarioCsv
    {
        public static string EscaparCampo(string valor)
        {
            if (valor.Contains(';') || valor.Contains('"') || valor.Contains('\n') || valor.Contains('\r'))
            {
                return $"\"{valor.Replace("\"", "\"\"")}\"";
            }

            return valor;
        }

        public static byte[] ConverterParaBytes(StringBuilder csv)
        {
            byte[] marcadorUtf8 = Encoding.UTF8.GetPreamble();
            byte[] conteudo = Encoding.UTF8.GetBytes(csv.ToString());

            return marcadorUtf8.Concat(conteudo).ToArray();
        }
    }
}
