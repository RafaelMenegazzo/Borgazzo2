namespace Borgazzo2._0.Components.Models
{
    public class Usuario
    {

        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public TIPO_ACESSO TipoAcesso { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;

        public ICollection<Aluguel> emprestimos { get; set; }
    }
}
