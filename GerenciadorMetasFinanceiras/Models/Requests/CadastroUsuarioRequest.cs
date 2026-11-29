namespace GerenciadorMetasFinanceiras.Core.Models.Requests
{
    public class CadastroUsuarioRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}