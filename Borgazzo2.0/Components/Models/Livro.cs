namespace Borgazzo2._0.Components.Models
{
    public class Livro
    {
        public int Id { get; set; }
        public string NomeLivro { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public string Editora { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataLancamento { get; set; }

        public ICollection<Aluguel> emprestimos { get; set; }

    }
}
