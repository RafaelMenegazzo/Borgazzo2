namespace Borgazzo2._0.Components.Models

{
    public class Aluguel
    {
        public int Id { get; set; }
        public int LivroId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime DataAluguel { get; set; }
        public DateTime DataDevolucao { get; set; }

        public Livro Livro { get; set; }
        public Usuario Usuario { get; set; }
    }
}
